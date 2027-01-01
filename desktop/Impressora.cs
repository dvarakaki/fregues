using System;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace Fregues;

/* a Bematech MP-4200 TH no USB. O Windows a mostra como porta serial, então não precisa de driver nem de janela de impressão.
   A página manda o texto pronto, uma linha por vez, como "estilo|texto". Estilos: c no centro, g grande (cabem 24 letras em vez de 48), a alta, n negrito, i imagem */
static class Impressora
{
    const string Usb = @"SYSTEM\CurrentControlSet\Enum\USB";
    static readonly byte[] Status = [0x1D, 0xF8, 0x31];
    static readonly object trava = new();

    public static Task<string> Confere() => Task.Run(() => Usa(null));
    public static Task<string> Imprime(string linhas) => Task.Run(() => Usa(Monta(linhas)));

    /* para não fechar o programa no meio de um papel */
    public static void Espera() { if (Monitor.TryEnter(trava, 5000)) Monitor.Exit(trava); }

    /* devolve "ok" ou o que impediu; a página escreve o recado para a pessoa */
    static string Usa(byte[]? papel)
    {
        lock (trava)
            try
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
            catch (UnauthorizedAccessException) { return "ocupada"; } /* outro programa abriu a porta */
            catch (Exception e) when (e is IOException or TimeoutException or InvalidOperationException) { return "erro"; }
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

    static byte[] Monta(string linhas)
    {
        var b = new MemoryStream();
        void Poe(params byte[] x) => b.Write(x, 0, x.Length);

        /* os comandos são do modo da Bematech; quem usa o outro modo em outro programa volta para ele no fim */
        Poe(0x1D, 0xF9, 0x20, 0x00);
        Poe(0x1B, 0x40, 0x1B, 0x74, 0x02); /* começa do zero, com os acentos da tabela 850 */
        foreach (var linha in linhas.Split('\n'))
        {
            var k = linha.IndexOf('|');
            if (k < 0) continue;
            byte Tem(char c) => (byte)(linha.IndexOf(c, 0, k) < 0 ? 0 : 1);
            if (Tem('i') == 1) { Imagem(linha.Substring(k + 1), Poe); continue; }
            Poe(0x1B, (byte)'a', Tem('c'));
            Poe(0x1B, (byte)'W', Tem('g'));
            Poe(0x1B, (byte)'d', (byte)(Tem('g') | Tem('a')));
            Poe(0x1B, (byte)(Tem('n') == 1 ? 'E' : 'F'));
            Poe(Encoding.GetEncoding(850).GetBytes(linha.Skip(k + 1).Where(c => !char.IsControl(c)).ToArray())); /* um nome digitado não pode virar comando */
            Poe((byte)'\n');
        }
        Poe(0x0A, 0x0A, 0x0A, 0x0A, 0x1B, (byte)'m'); /* passa da guilhotina e corta */
        Poe(0x1D, 0xF9, 0x1F, 0x31);
        return b.ToArray();
    }

    /* pontos em base64, da esquerda para a direita e de cima para baixo, um bit por ponto. A largura é sempre a do papel: 576 pontos, 72 bytes */
    static void Imagem(string base64, Action<byte[]> poe)
    {
        const int Largura = 72, Faixa = 128;
        byte[] pontos;
        try { pontos = Convert.FromBase64String(base64); } catch (FormatException) { return; }
        var altura = Math.Min(pontos.Length / Largura, 1000);
        for (var y = 0; y < altura; y += Faixa)
        {
            var n = Math.Min(Faixa, altura - y);
            poe([0x1D, 0x76, 0x30, 0x00, Largura, 0, (byte)n, 0]);
            poe(pontos.Skip(y * Largura).Take(n * Largura).ToArray());
        }
    }
}
