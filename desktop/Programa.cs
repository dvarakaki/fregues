using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace Fregues;

static class Programa
{
    [STAThread]
    static void Main()
    {
        AppDomain.CurrentDomain.AssemblyResolve += (_, e) =>
            Recurso(new AssemblyName(e.Name).Name + ".dll") is { } dll ? Assembly.Load(dll) : null;

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Form { Text = "Freguês" });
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
