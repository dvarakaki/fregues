using System;
using System.Drawing;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Fregues;

/* janela sem a barra de título do Windows. No lugar dela, uma faixa com as cores da página e os três botões.
   Para o Windows ela continua sendo uma janela comum: arrastar, encaixar nos cantos, sombra e animações são dele */
class Moldura : Form
{
    const int Minimiza = 8, Maximiza = 9, Fecha = 20; /* os nomes que o Windows dá aos botões: HTMINBUTTON, HTMAXBUTTON e HTCLOSE */
    static readonly int[] Botoes = [Minimiza, Maximiza, Fecha];
    static readonly Color Claro = Color.White, Escuro = Color.FromArgb(0x14, 0x17, 0x1f), Vermelho = Color.FromArgb(0xc4, 0x2b, 0x1c);
    static readonly string Letra = TemLetra("Segoe Fluent Icons") ? "Segoe Fluent Icons" : "Segoe MDL2 Assets"; /* Windows 11 e Windows 10 */

    int corte, sobre, aperta;
    Color esquerda = Color.FromArgb(0xee, 0xf0, 0xf4), direita = Color.FromArgb(0xee, 0xf0, 0xf4);
    bool ativa = true, mudando;

    protected Moldura() => SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

    /* a página diz as cores do topo dela; até "corte", em pixels da tela, vale a da esquerda */
    protected void Pinta(int corte, Color esquerda, Color direita)
    {
        (this.corte, this.esquerda, this.direita) = (corte, esquerda, direita);
        Redesenha();
    }

    bool TemFaixa => FormBorderStyle != FormBorderStyle.None; /* em tela cheia não tem */
    int Escala(int px) => (int)Math.Round(px * (IsHandleCreated ? GetDpiForWindow(Handle) : 96) / 96.0);
    int Altura => TemFaixa ? Escala(36) : 0;
    int Borda { get { var dpi = GetDpiForWindow(Handle); return GetSystemMetricsForDpi(33, dpi) + GetSystemMetricsForDpi(92, dpi); } }
    Rectangle Lugar(int botao) => new(ClientSize.Width - Escala(46) * (3 - Array.IndexOf(Botoes, botao)), 0, Escala(46), Altura);
    void Redesenha() => Invalidate(new Rectangle(0, 0, ClientSize.Width, Altura));
    void Arruma() { Padding = new Padding(0, Altura, 0, 0); Redesenha(); }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0, 0x37); /* pede para o Windows medir a moldura de novo, já sem a barra */
        Arruma();
    }

    /* ao restaurar, o Windows Forms refaz o tamanho somando a barra que não existe mais, e a janela cresceria a cada vez.
       O Windows já a devolveu no tamanho certo, então esse pedido é ignorado */
    protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
    {
        if (!mudando) base.SetBoundsCore(x, y, width, height, specified);
    }

    protected override void OnStyleChanged(EventArgs e) { base.OnStyleChanged(e); if (IsHandleCreated) Arruma(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (!TemFaixa) return;
        var g = e.Graphics;
        int largura = ClientSize.Width, meio = Math.Min(Math.Max(corte, 0), largura);
        using (var b = new SolidBrush(esquerda)) g.FillRectangle(b, 0, 0, meio, Altura);
        using (var b = new SolidBrush(direita)) g.FillRectangle(b, meio, 0, largura - meio, Altura);

        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        using var letra = new Font(Letra, Escala(10), GraphicsUnit.Pixel);
        using var centro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        foreach (var botao in Botoes)
        {
            var lugar = Lugar(botao);
            var fundo = lugar.Left < meio ? esquerda : direita;
            var tinta = fundo.GetBrightness() > .55 ? Escuro : Claro;
            if (sobre == botao)
            {
                fundo = botao == Fecha ? Vermelho : Mistura(fundo, tinta, aperta == botao ? .18 : .1);
                if (botao == Fecha) tinta = Claro;
                using var b = new SolidBrush(fundo);
                g.FillRectangle(b, lugar);
            }
            else if (!ativa) tinta = Mistura(tinta, fundo, .5);
            using var t = new SolidBrush(tinta);
            g.DrawString(botao switch { Minimiza => "\uE921", Maximiza => IsZoomed(Handle) ? "\uE923" : "\uE922", _ => "\uE8BB" }, letra, t, lugar, centro);
        }
    }

    static Color Mistura(Color a, Color b, double p) => Color.FromArgb((int)(a.R + (b.R - a.R) * p), (int)(a.G + (b.G - a.G) * p), (int)(a.B + (b.B - a.B) * p));

    static bool TemLetra(string nome) { using var f = new Font(nome, 10); return f.Name == nome; }

    /* o que há em cada ponto da faixa, para o Windows saber o que fazer com o mouse */
    int Ponto(Point p)
    {
        var borda = Borda;
        if (!IsZoomed(Handle) && p.Y < Escala(5)) return p.X < borda ? 13 : p.X >= ClientSize.Width - borda ? 14 : 12; /* puxar para mudar a altura */
        foreach (var botao in Botoes) if (Lugar(botao).Contains(p)) return botao;
        return 2; /* arrasta a janela; dois cliques maximizam */
    }

    void Sobre(int botao)
    {
        if (sobre == botao) return;
        sobre = botao;
        if (botao == 0) aperta = 0;
        Redesenha();
    }

    static bool Botao(int ponto) => Array.IndexOf(Botoes, ponto) >= 0;

    protected override void WndProc(ref Message m)
    {
        if (!TemFaixa) { base.WndProc(ref m); return; }
        var ponto = m.Msg is >= 0xA0 and <= 0xA3 ? (int)m.WParam : 0;
        switch (m.Msg)
        {
            case 0x83 when m.WParam != IntPtr.Zero: /* WM_NCCALCSIZE: as bordas ficam como o Windows quer, só a barra de cima some */
                var topo = Marshal.ReadInt32(m.LParam, 4);
                base.WndProc(ref m);
                Marshal.WriteInt32(m.LParam, 4, IsZoomed(Handle) ? topo + Borda : topo); /* maximizada, a borda fica para fora da tela */
                return;
            case 0x47: /* WM_WINDOWPOSCHANGED */
                mudando = true;
                try { base.WndProc(ref m); } finally { mudando = false; }
                return;
            case 0x84: /* WM_NCHITTEST */
                base.WndProc(ref m);
                var p = PointToClient(new Point(unchecked((int)m.LParam.ToInt64())));
                if (p.Y >= 0 && p.Y < Altura && p.X >= 0 && p.X < ClientSize.Width) m.Result = (IntPtr)Ponto(p);
                return;
            case 0x86: /* WM_NCACTIVATE: o -1 impede o Windows de desenhar a barra antiga */
                ativa = m.WParam != IntPtr.Zero;
                m.LParam = (IntPtr)(-1);
                base.WndProc(ref m);
                Redesenha();
                return;
            case 0xA0: /* WM_NCMOUSEMOVE */
                Sobre(Botao(ponto) ? ponto : 0);
                var avisa = new Rastro { tamanho = Marshal.SizeOf<Rastro>(), oque = 0x12, janela = Handle }; /* avisa quando o mouse sair */
                TrackMouseEvent(ref avisa);
                break;
            case 0x2A2: Sobre(0); break; /* WM_NCMOUSELEAVE */
            case 0xA1 or 0xA3 when Botao(ponto): /* apertou; só vale se soltar no mesmo botão */
                aperta = ponto;
                Redesenha();
                return;
            case 0xA2 when Botao(ponto):
                var vale = aperta == ponto;
                aperta = 0;
                Redesenha();
                if (vale) PostMessage(Handle, 0x112, (IntPtr)(ponto switch { Minimiza => 0xF020, Maximiza => IsZoomed(Handle) ? 0xF120 : 0xF030, _ => 0xF060 }), IntPtr.Zero);
                return;
            case 0x2E0: /* WM_DPICHANGED: foi para uma tela com outra escala */
                base.WndProc(ref m);
                Arruma();
                return;
        }
        base.WndProc(ref m);
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Rastro { public int tamanho, oque; public IntPtr janela; public int tempo; }

    [DllImport("user32.dll")] static extern bool TrackMouseEvent(ref Rastro r);
    [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr janela);
    [DllImport("user32.dll")] static extern int GetDpiForWindow(IntPtr janela);
    [DllImport("user32.dll")] static extern int GetSystemMetricsForDpi(int qual, int dpi);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr janela, int msg, IntPtr w, IntPtr l);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr janela, IntPtr depois, int x, int y, int l, int a, int como);
}
