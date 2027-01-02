using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace Fregues;

/* uma janela com uma página do sistema dentro */
class Janela : Moldura
{
    /* .localhost nunca sai do computador. Não mude: os dados da loja ficam presos a este endereço */
    const string Endereco = "https://fregues.localhost/";

    static Task<CoreWebView2Environment>? motor;
    protected readonly WebView2 web = new() { Dock = DockStyle.Fill };
    readonly string pagina;
    (FormWindowState estado, Rectangle lugar)? antes;

    protected Janela(string pagina)
    {
        this.pagina = pagina;
        Text = "Freguês";
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        ClientSize = new Size(1280, 800);
        MinimumSize = new Size(360, 480);
        Controls.Add(web);
    }

    public void ParaFrente()
    {
        if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Maximized;
        Activate();
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            await web.EnsureCoreWebView2Async(await (motor ??= Motor()));
            Prepara(web.CoreWebView2);
            web.CoreWebView2.Navigate(Endereco + pagina);
        }
        catch (WebView2RuntimeNotFoundException)
        {
            if (MessageBox.Show(this, "Falta neste computador o WebView2, uma peça gratuita da Microsoft que já vem no Windows 11.\n\nEla precisa de internet só para instalar, uma vez. Abrir a página da Microsoft agora?", "Freguês", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                AbreFora("https://developer.microsoft.com/pt-br/microsoft-edge/webview2/");
            Application.Exit();
        }
        catch (Exception erro) when (!IsDisposed)
        {
            MessageBox.Show(this, "O Freguês não conseguiu abrir.\n\n" + erro.Message, "Freguês", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Application.Exit();
        }
        catch (Exception) { /* a janela foi fechada antes de terminar de abrir */ }
    }

    static Task<CoreWebView2Environment> Motor()
    {
        Directory.CreateDirectory(Programa.Pasta);
        var dll = Path.Combine(Programa.Pasta, "WebView2Loader.dll");
        var bytes = Programa.Recurso("WebView2Loader.dll")!;
        if (!File.Exists(dll) || !File.ReadAllBytes(dll).SequenceEqual(bytes)) File.WriteAllBytes(dll, bytes);
        CoreWebView2Environment.SetLoaderDllFolderPath(Programa.Pasta);
        return CoreWebView2Environment.CreateAsync(null, Path.Combine(Programa.Pasta, "Dados"), new CoreWebView2EnvironmentOptions { Language = "pt-BR" });
    }

    void Prepara(CoreWebView2 c)
    {
        /* é um programa, não um navegador: sem F5, imprimir, ferramentas de desenvolvedor nem senhas salvas */
        var s = c.Settings;
        s.AreBrowserAcceleratorKeysEnabled = s.AreDevToolsEnabled = s.IsStatusBarEnabled = false;
        s.IsPasswordAutosaveEnabled = s.IsGeneralAutofillEnabled = s.IsSwipeNavigationEnabled = false;
        s.IsReputationCheckingRequired = false; /* só abre páginas daqui de dentro, não há o que consultar na internet */
        c.ContextMenuRequested += (_, e) => e.Handled = !e.ContextMenuTarget.IsEditable;

        c.AddWebResourceRequestedFilter(Endereco + "*", CoreWebView2WebResourceContext.All);
        c.WebResourceRequested += Atende;

        c.WebMessageReceived += (_, e) => { if (Daqui(e.Source)) Topo(e.TryGetWebMessageAsString()); };
        c.DocumentTitleChanged += (_, _) => Text = c.DocumentTitle;
        c.ContainsFullScreenElementChanged += (_, _) => TelaCheia(c.ContainsFullScreenElement);
        c.NavigationStarting += (_, e) => { if (!Daqui(e.Uri)) { e.Cancel = true; if (e.IsUserInitiated) AbreFora(e.Uri); } };
        c.NewWindowRequested += (_, e) =>
        {
            e.Handled = true;
            if (Daqui(e.Uri)) AbrePagina(new Uri(e.Uri).AbsolutePath.TrimStart('/'));
            else if (e.IsUserInitiated) AbreFora(e.Uri);
        };
        /* a página só pede a localização depois que a pessoa toca em "Usar minha localização", e o microfone, em "Começar a gravar"; a outra é para salvar mais de uma cópia seguida */
        c.PermissionRequested += (_, e) =>
        {
            if (e.PermissionKind is not (CoreWebView2PermissionKind.Geolocation or CoreWebView2PermissionKind.Microphone or CoreWebView2PermissionKind.MultipleAutomaticDownloads) || !Daqui(e.Uri)) return;
            e.State = CoreWebView2PermissionState.Allow;
            e.SavesInProfile = false;
        };
        c.DownloadStarting += SalvaCopia;
        c.ProcessFailed += (_, e) =>
        {
            if (e.ProcessFailedKind == CoreWebView2ProcessFailedKind.RenderProcessExited) c.Reload();
            else if (e.ProcessFailedKind == CoreWebView2ProcessFailedKind.BrowserProcessExited) BeginInvoke(new Action(() =>
            {
                MessageBox.Show(this, "O Freguês parou de responder e vai fechar. Abra de novo: o que já estava salvo continua lá.", "Freguês", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.Exit();
            }));
        };
    }

    /* a página manda "topo;228;#2140c4;#eef0f4": até onde vai a primeira cor, e as duas cores */
    void Topo(string? recado)
    {
        var p = recado?.Split(';') ?? [];
        if (p.Length != 4 || p[0] != "topo" || !int.TryParse(p[1], out var ate)) return;
        try { Pinta(ate, ColorTranslator.FromHtml(p[2]), ColorTranslator.FromHtml(p[3])); } catch (Exception) { /* cor que não existe: fica como estava */ }
    }

    protected virtual void AbrePagina(string pagina) { }

    static bool Daqui(string uri) => uri.StartsWith(Endereco, StringComparison.OrdinalIgnoreCase);

    static void AbreFora(string uri)
    {
        if (!Uri.TryCreate(uri, UriKind.Absolute, out var u) || u.Scheme != Uri.UriSchemeHttps) return;
        try { Process.Start(new ProcessStartInfo(u.AbsoluteUri) { UseShellExecute = true }); } catch (System.ComponentModel.Win32Exception) { }
    }

    /* /dados/... é o arquivo da loja e /impressora?usb ou ?bt, uma impressora térmica; o resto é o site embutido */
    async void Atende(object? quem, CoreWebView2WebResourceRequestedEventArgs e)
    {
        var motor = web.CoreWebView2.Environment;
        var uri = new Uri(e.Request.Uri);
        var imprime = uri.AbsolutePath == "/impressora";
        if (!imprime && !uri.AbsolutePath.StartsWith("/dados/")) { e.Response = Responde(motor, uri.AbsolutePath); return; }

        CoreWebView2WebResourceResponse Diz(int codigo, byte[]? corpo = null) =>
            motor.CreateWebResourceResponse(corpo is null ? null : new MemoryStream(corpo), codigo, codigo == 200 ? "OK" : "Erro", "Content-Type: application/json; charset=utf-8\r\nCache-Control: no-store");
        var espera = e.GetDeferral();
        try
        {
            var corpo = new MemoryStream();
            e.Request.Content?.CopyTo(corpo);
            if (imprime)
            {
                if (Impressora.Qual(uri.Query.TrimStart('?')) is not { } qual) { e.Response = Diz(404); return; }
                var deu = e.Request.Method == "POST" ? await qual.Imprime(Encoding.UTF8.GetString(corpo.ToArray())) : await qual.Confere();
                e.Response = Diz(200, Encoding.UTF8.GetBytes($"\"{deu}\""));
                return;
            }
            var nome = uri.AbsolutePath.Substring("/dados/".Length);
            if (e.Request.Method == "PUT" && nome == "loja")
            {
                await Dados.Grava(corpo.ToArray(), uri.Query == "?antes");
                e.Response = Diz(200);
            }
            else if (nome == "copias") e.Response = Diz(200, Encoding.UTF8.GetBytes("[" + string.Join(",", (await Dados.Lista()).Select(n => $"\"{n}\"")) + "]"));
            else e.Response = await Dados.Le(nome) is { } dados ? Diz(200, dados) : Diz(404);
        }
        catch (Exception erro) when (erro is IOException or UnauthorizedAccessException or InvalidDataException) { e.Response = Diz(500); }
        finally { espera.Complete(); }
    }

    /* o único arquivo que o sistema baixa é a cópia de segurança; a pessoa escolhe onde guardar */
    void SalvaCopia(object? quem, CoreWebView2DownloadStartingEventArgs e)
    {
        e.Handled = true;
        var baixa = e.DownloadOperation;
        if (!baixa.Uri.StartsWith("blob:" + Endereco, StringComparison.OrdinalIgnoreCase)) { e.Cancel = true; return; }
        var espera = e.GetDeferral();
        BeginInvoke(new Action(() =>
        {
            using var onde = new SaveFileDialog { Title = "Salvar a cópia de segurança", Filter = "Cópia do Freguês|*.fregues", DefaultExt = "fregues", FileName = Path.GetFileName(e.ResultFilePath) };
            if (onde.ShowDialog(this) == DialogResult.OK)
            {
                e.ResultFilePath = onde.FileName;
                baixa.StateChanged += (_, _) =>
                {
                    if (baixa.State != CoreWebView2DownloadState.InProgress) web.CoreWebView2?.PostWebMessageAsString(baixa.State == CoreWebView2DownloadState.Completed ? "copia-salva" : "copia-falhou");
                };
            }
            else { e.Cancel = true; web.CoreWebView2.PostWebMessageAsString("copia-desistiu"); }
            espera.Complete();
        }));
    }

    static CoreWebView2WebResourceResponse Responde(CoreWebView2Environment motor, string caminho)
    {
        var nome = caminho == "/" ? "/index.html" : caminho;
        if (Programa.Recurso("site" + nome) is not { } corpo) return motor.CreateWebResourceResponse(null, 404, "Not Found", "");
        var tipo = Path.GetExtension(nome) switch
        {
            ".html" => "text/html; charset=utf-8",
            ".css" => "text/css; charset=utf-8",
            ".woff2" => "font/woff2",
            ".webp" => "image/webp",
            _ => "text/plain; charset=utf-8"
        };
        /* no-store: depois de atualizar o .exe, a página velha não pode voltar do cache */
        return motor.CreateWebResourceResponse(new MemoryStream(corpo), 200, "OK", $"Content-Type: {tipo}\r\nCache-Control: no-store");
    }

    void TelaCheia(bool liga)
    {
        if (liga && antes is null)
        {
            antes = (WindowState, WindowState == FormWindowState.Normal ? Bounds : RestoreBounds);
            var tela = Screen.FromControl(this).Bounds;
            WindowState = FormWindowState.Normal;
            FormBorderStyle = FormBorderStyle.None;
            Bounds = tela;
        }
        else if (!liga && antes is { } a)
        {
            antes = null;
            FormBorderStyle = FormBorderStyle.Sizable;
            Bounds = a.lugar;
            WindowState = a.estado;
        }
    }
}

/* o sistema que a loja usa; fechar esta janela fecha tudo */
sealed class JanelaLoja : Janela
{
    JanelaPainel? painel;
    bool fechando, salvo;

    public JanelaLoja() : base("index.html")
    {
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
    }

    /* a página grava logo depois de cada mudança; aqui só garante a última antes de sair */
    protected override async void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.Cancel || salvo || web.CoreWebView2 is null || e.CloseReason is CloseReason.WindowsShutDown or CloseReason.ApplicationExitCall) return;
        e.Cancel = true;
        if (fechando) return;
        fechando = true;
        var deu = false;
        try
        {
            var salva = web.CoreWebView2.ExecuteScriptAsync("window.salvaAgora ? salvaAgora() : true");
            deu = await Task.WhenAny(salva, Task.Delay(15000)) == salva && await salva == "true";
        }
        catch (Exception erro) when (erro is InvalidOperationException or System.Runtime.InteropServices.COMException) { }
        fechando = false;
        if (!deu && MessageBox.Show(this, "Não consegui salvar as últimas mudanças. Confira se o computador tem espaço livre.\n\nFechar mesmo assim?", "Freguês", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        salvo = true;
        Close();
    }

    protected override void AbrePagina(string pagina)
    {
        if (pagina != "painel.html") return;
        if (painel is { IsDisposed: false }) { painel.ParaFrente(); return; }
        painel = new JanelaPainel(Screen.AllScreens.FirstOrDefault(t => !t.Equals(Screen.FromControl(this))));
        painel.Show();
    }
}

/* o painel de senhas; se há uma TV ligada como segunda tela, já abre nela */
sealed class JanelaPainel : Janela
{
    public JanelaPainel(Screen? tv) : base("painel.html")
    {
        if (tv is null) { StartPosition = FormStartPosition.CenterScreen; return; }
        StartPosition = FormStartPosition.Manual;
        Location = tv.WorkingArea.Location;
        WindowState = FormWindowState.Maximized;
    }
}
