using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Fregues;

static class Programa
{
    /* o Windows cria esta pasta por usuário; ela sobrevive à troca do .exe por uma versão nova */
    public static readonly string Pasta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Fregues");

    [STAThread]
    static void Main()
    {
        AppDomain.CurrentDomain.AssemblyResolve += (_, e) =>
            Recurso(new AssemblyName(e.Name).Name + ".dll") is { } dll ? Assembly.Load(dll) : null;

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Abre();
    }

    /* fora do Main porque usa as DLLs embutidas, que só carregam depois do AssemblyResolve */
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Abre()
    {
        Application.Run(new JanelaLoja());
    }

    public static byte[]? Recurso(string nome)
    {
        using var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(nome);
        if (s is null) return null;
        var b = new MemoryStream();
        s.CopyTo(b);
        return b.ToArray();
    }
}
