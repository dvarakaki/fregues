using System;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace Fregues;

/* as impressoras térmicas da loja, uma classe por modelo. Nenhuma precisa de driver nem de janela de impressão.
   A página manda o texto pronto, uma linha por vez, como "estilo|texto". Estilos: c no centro, g grande (metade das letras por linha), a alta, n negrito, i imagem */
abstract class Impressora
{
    static readonly Impressora usb = new Bematech();
    readonly object trava = new();

    /* a página chama cada uma pela ligação */
    public static Impressora? Qual(string nome) => nome == "usb" ? usb : null;

    public Task<string> Confere() => Task.Run(() => Usa(null));
    public Task<string> Imprime(string linhas) => Task.Run(() => Usa(Monta(linhas)));

    /* para não fechar o programa no meio de um papel */
    public static void Espera() { if (Monitor.TryEnter(usb.trava, 5000)) Monitor.Exit(usb.trava); }

    /* devolve "ok" ou o que impediu; a página escreve o recado para a pessoa */
    string Usa(byte[]? papel)
    {
        lock (trava)
            try { return Conversa(papel); }
            catch (UnauthorizedAccessException) { return "ocupada"; } /* outro programa abriu a porta */
            catch (Exception e) when (e is IOException or TimeoutException or InvalidOperationException) { return "erro"; }
    }

    /* sem papel, só confere */
    protected abstract string Conversa(byte[]? papel);

    /* pontos por linha, em bytes */
    protected abstract int Largura { get; }
    protected abstract int Tabela { get; }
    protected abstract byte[] Comeco { get; }
    protected abstract byte[] Fim { get; }
    protected abstract byte[] Letra(bool grande, bool alta, bool negrito);

    byte[] Monta(string linhas)
    {
        var b = new MemoryStream();
        void Poe(params byte[] x) => b.Write(x, 0, x.Length);

        Poe(Comeco);
        foreach (var linha in linhas.Split('\n'))
        {
            var k = linha.IndexOf('|');
            if (k < 0) continue;
            bool Tem(char c) => linha.IndexOf(c, 0, k) >= 0;
            if (Tem('i')) { Imagem(linha.Substring(k + 1), Poe); continue; }
            Poe(0x1B, (byte)'a', (byte)(Tem('c') ? 1 : 0));
            Poe(Letra(Tem('g'), Tem('g') || Tem('a'), Tem('n')));
            Poe(Encoding.GetEncoding(Tabela).GetBytes(linha.Skip(k + 1).Where(c => !char.IsControl(c)).ToArray())); /* um nome digitado não pode virar comando */
            Poe((byte)'\n');
        }
        Poe(Fim);
        return b.ToArray();
    }

    /* pontos em base64, da esquerda para a direita e de cima para baixo, um bit por ponto. A largura é sempre a do papel */
    void Imagem(string base64, Action<byte[]> poe)
    {
        const int Faixa = 128;
        byte[] pontos;
        try { pontos = Convert.FromBase64String(base64); } catch (FormatException) { return; }
        var altura = Math.Min(pontos.Length / Largura, 1000);
        for (var y = 0; y < altura; y += Faixa)
        {
            var n = Math.Min(Faixa, altura - y);
            poe([0x1D, 0x76, 0x30, 0x00, (byte)Largura, 0, (byte)n, 0]);
            poe(pontos.Skip(y * Largura).Take(n * Largura).ToArray());
        }
    }
}

/* a Bematech MP-4200 TH no cabo USB, papel de 80 mm com guilhotina. O Windows a mostra como porta serial */
class Bematech : Impressora
{
    const string Usb = @"SYSTEM\CurrentControlSet\Enum\USB";
    static readonly byte[] Status = [0x1D, 0xF8, 0x31];

    protected override int Largura => 72;
    protected override int Tabela => 850;
    /* os comandos são do modo da Bematech; quem usa o outro modo em outro programa volta para ele no fim */
    protected override byte[] Comeco => [0x1D, 0xF9, 0x20, 0x00, 0x1B, 0x40, 0x1B, 0x74, 0x02];
    protected override byte[] Fim => [0x0A, 0x0A, 0x0A, 0x0A, 0x1B, (byte)'m', 0x1D, 0xF9, 0x1F, 0x31]; /* passa da guilhotina e corta */
    protected override byte[] Letra(bool grande, bool alta, bool negrito) =>
        [0x1B, (byte)'W', (byte)(grande ? 1 : 0), 0x1B, (byte)'d', (byte)(alta ? 1 : 0), 0x1B, (byte)(negrito ? 'E' : 'F')];

    protected override string Conversa(byte[]? papel)
    {
        if (Porta() is not { } nome) return "sem-impressora";
        using var p = new SerialPort(nome, 115200, Parity.None, 8, StopBits.One) { DtrEnable = true, RtsEnable = true, WriteTimeout = 15000 };
        p.Open();
        GC.SuppressFinalize(p.BaseStream); /* se o cabo sair agora, o .NET Framework derrubaria o programa ao limpar a porta */

        var antes = Pergunta(p, 2000);
        if (antes != "ok" || papel is null) return antes == "muda" ? "erro" : antes;
        p.Write(papel, 0, papel.Length);
        /* a resposta vem depois do papel, então também acusa o que deu errado no meio */
        var depois = Pergunta(p, 10000);
        return depois == "muda" ? "duvida" : depois;
    }

    /* o número da COM muda de um computador para outro; o fabricante (0B1B) não */
    static string? Porta()
    {
        var ligadas = SerialPort.GetPortNames();
        using var usb = Registry.LocalMachine.OpenSubKey(Usb);
        foreach (var tipo in usb?.GetSubKeyNames().Where(n => n.StartsWith("VID_0B1B", StringComparison.OrdinalIgnoreCase)) ?? [])
        {
            using var modelo = usb!.OpenSubKey(tipo);
            foreach (var aparelho in modelo?.GetSubKeyNames() ?? [])
            {
                using var dados = modelo!.OpenSubKey(aparelho + @"\Device Parameters");
                if (dados?.GetValue("PortName") is string porta && ligadas.Contains(porta, StringComparer.OrdinalIgnoreCase)) return porta;
            }
        }
        return null;
    }

    static string Pergunta(SerialPort p, int espera)
    {
        p.DiscardInBuffer();
        p.Write(Status, 0, Status.Length);
        for (var fim = Environment.TickCount + espera; p.BytesToRead < 5; Thread.Sleep(30))
            if (Environment.TickCount - fim > 0) return "muda";
        var s = new byte[5];
        p.Read(s, 0, 5);
        if ((s[1] & 0x80) == 0) return "tampa";
        if ((s[1] & 0x24) != 0) return "sem-papel";
        return (s[0] & 0x08) != 0 || (s[1] & 0x40) != 0 || (s[2] & 0x68) != 0 ? "erro" : "ok";
    }
}
