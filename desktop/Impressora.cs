using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace Fregues;

/* as impressoras térmicas da loja. Nenhuma precisa de driver nem de janela de impressão.
   A página manda o texto pronto, uma linha por vez, como "estilo|texto". Estilos: c no centro, g grande (metade das letras por linha), a alta, n negrito, i imagem */
abstract class Impressora
{
    static readonly Impressora usb = new Bematech(), bt = new Bisofice();
    readonly object trava = new();

    /* a página chama cada uma pela ligação: usb ou bt */
    public static Impressora? Qual(string nome) => nome == "usb" ? usb : nome == "bt" ? bt : null;

    public Task<string> Confere() => Task.Run(() => Usa(null));
    public Task<string> Imprime(string linhas) => Task.Run(() => Usa(Monta(linhas)));

    /* para não fechar o programa no meio de um papel */
    public static void Espera() { foreach (var i in new[] { usb, bt }) if (Monitor.TryEnter(i.trava, 5000)) Monitor.Exit(i.trava); }

    /* devolve "ok" ou o que impediu; a página escreve o recado para a pessoa */
    string Usa(byte[]? papel)
    {
        lock (trava)
            try { return Conversa(papel); }
            catch (UnauthorizedAccessException) { return "ocupada"; } /* outro programa abriu a porta */
            catch (Exception e) when (e is IOException or TimeoutException or InvalidOperationException or SocketException) { return "erro"; }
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

/* a Bisofice portátil (MPT-II) por Bluetooth, papel de 58 mm sem guilhotina. Basta estar pareada no Windows */
class Bisofice : Impressora
{
    const string Ligacoes = @"SYSTEM\CurrentControlSet\Enum\", Aparelhos = @"SYSTEM\CurrentControlSet\Services\BTHPORT\Parameters\Devices\";

    protected override int Largura => 48;
    protected override int Tabela => 860;
    protected override byte[] Comeco => [0x1B, 0x40, 0x1C, 0x2E, 0x1B, 0x74, 0x03]; /* sem o modo chinês, que engole os acentos */
    protected override byte[] Fim => [0x0A, 0x0A, 0x0A]; /* passa da serrilha */
    protected override byte[] Letra(bool grande, bool alta, bool negrito) =>
        [0x1D, 0x21, (byte)((grande ? 0x10 : 0) | (alta ? 0x01 : 0)), 0x1B, (byte)'E', (byte)(negrito ? 1 : 0)];

    protected override string Conversa(byte[]? papel)
    {
        var pareadas = Pareadas();
        if (pareadas.Count == 0) return "sem-impressora";
        /* parada há um tempo, ela pode perder a primeira chamada; com papel para sair, vale insistir */
        using var s = (papel is null ? pareadas : pareadas.Concat(pareadas)).Select(Liga).FirstOrDefault(x => x is not null);
        if (s is null) return "desligada";

        var antes = Situacao(s);
        if (antes != "ok" || papel is null) return antes;
        for (var i = 0; i < papel.Length;) i += s.Send(papel, i, papel.Length - i, SocketFlags.None);
        /* esta resposta só vem depois do papel; a outra vem na hora e diz o que houve */
        if (Pergunta(s, 20000, 0x1D, (byte)'r', 1) is null) return Situacao(s) is var agora && agora is "sem-papel" or "tampa" ? agora : "duvida";
        return Situacao(s);
    }

    static string Situacao(Socket s)
    {
        if (Pergunta(s, 3000, 0x10, 0x04, 2) is not { } geral || Pergunta(s, 3000, 0x10, 0x04, 4) is not { } rolo) return "erro";
        if ((geral & 0x04) != 0) return "tampa";
        if ((geral & 0x20) != 0 || (rolo & 0x60) != 0) return "sem-papel";
        return (geral & 0x40) != 0 ? "erro" : "ok";
    }

    static byte? Pergunta(Socket s, int espera, params byte[] comando)
    {
        var r = new byte[1];
        while (s.Available > 0) s.Receive(r);
        s.Send(comando);
        return s.Poll(espera * 1000, SelectMode.SelectRead) && s.Receive(r) == 1 ? r[0] : null;
    }

    static Socket? Liga(ulong endereco)
    {
        var s = new Socket((AddressFamily)32, SocketType.Stream, (ProtocolType)3) { SendTimeout = 20000 };
        try { s.Connect(new Serial(endereco)); return s; }
        catch (SocketException) { s.Dispose(); return null; }
    }

    /* o Windows também guarda aparelhos que só passaram por perto; valem os pareados que se dizem impressora */
    static List<ulong> Pareadas()
    {
        var l = new List<ulong>();
        foreach (var tipo in new[] { "BTHENUM", "BTHLE" })
        {
            using var ligacao = Registry.LocalMachine.OpenSubKey(Ligacoes + tipo);
            foreach (var n in ligacao?.GetSubKeyNames().Where(n => n.StartsWith("DEV_", StringComparison.OrdinalIgnoreCase)) ?? [])
            {
                var endereco = n.Substring(4);
                using var dados = Registry.LocalMachine.OpenSubKey(Aparelhos + endereco);
                if (dados is null || !ulong.TryParse(endereco, System.Globalization.NumberStyles.HexNumber, null, out var e) || l.Contains(e)) continue;
                var nome = Encoding.UTF8.GetString(dados.GetValue("Name") as byte[] ?? dados.GetValue("LEName") as byte[] ?? []);
                if ((dados.GetValue("COD") is int classe && (classe & 0x1F80) is 0x0680) || nome.StartsWith("MPT-", StringComparison.OrdinalIgnoreCase)) l.Add(e);
            }
        }
        return l;
    }

    /* endereço do serviço de porta serial do aparelho, que o .NET não traz pronto */
    sealed class Serial(ulong endereco) : System.Net.EndPoint
    {
        static readonly byte[] Servico = new Guid("00001101-0000-1000-8000-00805F9B34FB").ToByteArray();
        public override AddressFamily AddressFamily => (AddressFamily)32;
        public override System.Net.SocketAddress Serialize()
        {
            var a = new System.Net.SocketAddress(AddressFamily, 30);
            var n = BitConverter.GetBytes(endereco);
            for (var i = 0; i < 8; i++) a[2 + i] = n[i];
            for (var i = 0; i < 16; i++) a[10 + i] = Servico[i];
            return a;
        }
    }
}
