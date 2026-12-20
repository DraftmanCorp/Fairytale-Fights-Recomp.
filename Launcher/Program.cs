using System;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyVersion(FairyTaleRecompLauncher.LauncherPaths.AppVersion + ".0")]
[assembly: AssemblyFileVersion(FairyTaleRecompLauncher.LauncherPaths.AppVersion + ".0")]
[assembly: AssemblyInformationalVersion(FairyTaleRecompLauncher.LauncherPaths.AppVersion)]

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
