using System;
using System.Windows.Forms;

namespace Fregues;

static class Programa
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Form { Text = "Freguês" });
    }
}
