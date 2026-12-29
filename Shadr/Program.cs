using Velopack;

namespace Shadr;

static class Program
{
    /// <summary>Puts Shadr in the tray. Launching it again does nothing, as it's there already.</summary>
    [STAThread]
    static void Main()
    {
        // First, as Velopack requires: the installer runs the app to install, update and uninstall it. Uninstalling takes the
        // app out of Start with Windows.
        VelopackApp.Build().OnBeforeUninstallFastCallback(_ => StartWithWindows.Forget()).Run();

        using var instance = new Mutex(true, @"Local\Shadr", out var isFirst);
        if (!isFirst)
        {
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.SetColorMode(SystemColorMode.Dark);
        Application.Run(new Tray());
    }
}
