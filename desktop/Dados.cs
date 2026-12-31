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
   loja-anterior...  como estava uma gravação antes */
static class Dados
{
    static readonly string Atual = Path.Combine(Programa.Pasta, "loja.json.gz");
    static readonly string Anterior = Path.Combine(Programa.Pasta, "loja-anterior.json.gz");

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
        _ => null
    });

    public static Task<bool> Grava(byte[] json) => NaFila(() =>
    {
        if (json.Length < 2 || json[0] != '{' || json[json.Length - 1] != '}') throw new InvalidDataException("Os dados chegaram pela metade.");
        Directory.CreateDirectory(Programa.Pasta);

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
