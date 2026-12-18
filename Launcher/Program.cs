using System;
using System.Windows.Forms;

namespace FairyTaleRecompLauncher
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            // Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LauncherForm());
        }
    }
}
