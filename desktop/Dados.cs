using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Fregues;

/* os dados da loja em arquivo. Fica compactado porque é regravado a cada mudança; o gzip também acusa arquivo estragado.
   loja.json.gz      o que vale agora
   loja-anterior...  como estava uma gravação antes
   Copias\           uma por dia, e uma antes de cada mudança que troca ou apaga tudo */
static class Dados
{
    const int Dias = 30, Antes = 10;
    static readonly string Atual = Path.Combine(Programa.Pasta, "loja.json.gz");
    static readonly string Anterior = Path.Combine(Programa.Pasta, "loja-anterior.json.gz");
    static readonly string Copias = Path.Combine(Programa.Pasta, "Copias");
    static readonly Regex NomeCopia = new(@"^\d{4}-\d\d-\d\d(_\d{6}_antes)?$");

    /* um pedido por vez, na ordem em que a página mandou */
    static readonly object trava = new();
    static Task fila = Task.CompletedTask;

    static Task<T> NaFila<T>(Func<T> f)
    {
        lock (trava)
        {
            var t = fila.ContinueWith(_ => f(), CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
            fila = t;
            return t;
        }
    }

    /* para não fechar o programa no meio de uma gravação */
    public static void Espera() { try { fila.Wait(5000); } catch (AggregateException) { } }

    public static Task<byte[]?> Le(string nome) => NaFila(() => nome switch
    {
        "loja" => Abre(Atual),
        "loja-anterior" => Abre(Anterior),
        _ => NomeCopia.IsMatch(nome) ? Abre(Path.Combine(Copias, nome + ".json.gz")) : null
    });

    /* os nomes das cópias, da mais nova para a mais velha */
    public static Task<string[]> Lista() => NaFila(() => Nomes().OrderByDescending(n => n, StringComparer.Ordinal).ToArray());

    public static Task<bool> Grava(byte[] json, bool copiaAntes) => NaFila(() =>
    {
        if (json.Length < 2 || json[0] != '{' || json[json.Length - 1] != '}') throw new InvalidDataException("Os dados chegaram pela metade.");
        Directory.CreateDirectory(Copias);
        if (File.Exists(Atual))
        {
            /* sem esta cópia não dá para voltar atrás, então aqui a falha impede a troca; a do dia não pode parar a loja */
            if (copiaAntes) Copia(DateTime.Now.ToString("yyyy-MM-dd_HHmmss", CultureInfo.InvariantCulture) + "_antes");
            else try { Copia(DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }

        /* grava ao lado e só depois troca: se faltar luz no meio, o arquivo que vale continua inteiro */
        var novo = Atual + ".novo";
        using (var f = new FileStream(novo, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            using (var z = new GZipStream(f, CompressionLevel.Fastest, true)) z.Write(json, 0, json.Length);
            f.Flush(true);
        }
        Insiste(() => { if (File.Exists(Atual)) File.Replace(novo, Atual, Anterior, true); else File.Move(novo, Atual); return true; });
        return true;
    });

    static void Copia(string nome)
    {
        var destino = Path.Combine(Copias, nome + ".json.gz");
        if (File.Exists(destino)) return;
        File.Copy(Atual, destino + ".novo", true);
        File.Move(destino + ".novo", destino);
        var todas = Nomes().OrderByDescending(n => n, StringComparer.Ordinal).ToLookup(n => n.EndsWith("_antes"));
        foreach (var velha in todas[false].Skip(Dias).Concat(todas[true].Skip(Antes))) File.Delete(Path.Combine(Copias, velha + ".json.gz"));
    }

    static IEnumerable<string> Nomes() => !Directory.Exists(Copias) ? [] :
        Directory.GetFiles(Copias, "*.json.gz").Select(f => Path.GetFileName(f).Replace(".json.gz", "")).Where(n => NomeCopia.IsMatch(n));

    static byte[]? Abre(string arquivo) => Insiste(() =>
    {
        if (!File.Exists(arquivo)) return null;
        using var f = File.OpenRead(arquivo);
        using var z = new GZipStream(f, CompressionMode.Decompress);
        var b = new MemoryStream();
        z.CopyTo(b);
        return b.ToArray();
    });

    /* antivírus e programas de cópia às vezes seguram o arquivo por um instante */
    static T Insiste<T>(Func<T> f)
    {
        for (var i = 0; ; i++)
            try { return f(); }
            catch (IOException) when (i < 10) { Thread.Sleep(50 + 20 * i); }
    }
}
