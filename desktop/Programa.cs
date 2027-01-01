using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace Fregues;

static class Programa
{
    /* uma pasta por usuário do Windows; ela sobrevive à troca do .exe por uma versão nova */
    public static readonly string Pasta = Environment.GetEnvironmentVariable("FREGUES_PASTA") ?? /* para testar sem tocar nos dados de verdade */
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Fregues");

    [STAThread]
    static void Main()
    {
        AppDomain.CurrentDomain.AssemblyResolve += (_, e) =>
            Recurso(new AssemblyName(e.Name).Name + ".dll") is { } dll ? Assembly.Load(dll) : null;

        /* duas janelas do sistema gravariam uma por cima da outra; abrir de novo só traz a primeira para a frente */
        var nome = @"Local\Fregues." + Pasta.ToLowerInvariant().Replace('\\', '/');
        using var unico = new Mutex(true, nome + ".Aberto", out var primeiro);
        using var chama = new EventWaitHandle(false, EventResetMode.AutoReset, nome + ".Mostra");
        if (!primeiro) { AllowSetForegroundWindow(-1); chama.Set(); return; }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Abre(chama);
    }

    /* fora do Main porque usa as DLLs embutidas, que só carregam depois do AssemblyResolve */
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Abre(WaitHandle chama)
    {
        var loja = new JanelaLoja();
        ThreadPool.RegisterWaitForSingleObject(chama, (_, _) =>
        {
            try { loja.BeginInvoke(new Action(loja.ParaFrente)); } catch (InvalidOperationException) { }
        }, null, Timeout.Infinite, false);
        Application.Run(loja);
        Dados.Espera();
        Impressora.Espera();
    }

    public static byte[]? Recurso(string nome)
    {
        using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(nome);
        if (s is null) return null;
        var b = new MemoryStream();
        s.CopyTo(b);
        return b.ToArray();
    }

    [DllImport("user32.dll")]
    static extern bool AllowSetForegroundWindow(int processo);
}
