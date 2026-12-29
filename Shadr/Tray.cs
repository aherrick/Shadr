using System.Diagnostics;
using System.Security;
using Velopack;
using Velopack.Sources;

namespace Shadr;

/// <summary>
/// The tray icon. Right-click it for the version, to pick a brightness, start with Windows, update or exit. Double-click it
/// to go back to 100%.
/// </summary>
sealed class Tray : ApplicationContext
{
    /// <summary>The project on GitHub, where the releases are.</summary>
    const string Repository = "https://github.com/aherrick/Shadr";

    // Updates an installed copy, only when the user asks. It reads only the newest release, through GitHub's link to it.
    // Velopack's own GitHub source reads the 10 newest.
    readonly UpdateManager updates = new(new SimpleWebSource($"{Repository}/releases/latest/download/"));
    readonly Dictionary<int, ToolStripMenuItem> levels = [];
    readonly NotifyIcon icon;

    public Tray()
    {
        var menu = new ContextMenuStrip();
        // The version running, which opens the project on GitHub. A copy run from a build has none.
        var name = updates.CurrentVersion is { } running ? $"Shadr v{running}" : "Shadr (build)";
        menu.Items.Add(name, null, (_, _) => Process.Start(new ProcessStartInfo(Repository) { UseShellExecute = true }));
        menu.Items.Add(new ToolStripSeparator());
        foreach (var percent in (int[])[25, 50, 75, 100, 125, 150])
        {
            menu.Items.Add(levels[percent] = new($"{percent}%", null, (_, _) => Set(percent)));
        }
        menu.Items.Add(new ToolStripSeparator());
        var startup = new ToolStripMenuItem("Start with Windows");
        startup.Click += (_, _) => Toggle();
        menu.Opening += (_, _) => startup.Checked = StartWithWindows.IsOn;
        menu.Items.Add(startup);
        menu.Items.Add(new ToolStripSeparator());
        var update = new ToolStripMenuItem("Check for updates");
        update.Click += async (_, _) => await Update(update);
        menu.Items.Add(update);
        menu.Items.Add("Exit", null, (_, _) => ExitThread());
        levels[100].Checked = true;

        icon = new NotifyIcon { Icon = AppIcon(), Text = name, ContextMenuStrip = menu, Visible = true };
        icon.DoubleClick += (_, _) => Set(100);
    }

    void Set(int percent)
    {
        if (!Brightness.Set(percent))
        {
            Say("Windows didn't let Shadr change the brightness. Only one app at a time can change the screen's colors, so another one may be doing that now, such as Magnifier or f.lux.", MessageBoxIcon.Warning);
            return;
        }
        foreach (var (level, item) in levels)
        {
            item.Checked = level == percent;
        }
    }

    static void Toggle()
    {
        try
        {
            StartWithWindows.Set(!StartWithWindows.IsOn);
        }
        catch (Exception e) when (e is UnauthorizedAccessException or SecurityException or IOException)
        {
            Say($"Start with Windows was not changed. {e.Message}", MessageBoxIcon.Warning);
        }
    }

    // Looks for a new version, offers it, then downloads and installs it. The user asked, so every answer is a message box:
    // "do not disturb" would hold back a notification, and it would look as if nothing happened.
    async Task Update(ToolStripMenuItem item)
    {
        if (!updates.IsInstalled)
        {
            Say("Only an installed copy updates itself. This one runs from a build.");
            return;
        }
        item.Enabled = false;
        try
        {
            item.Text = "Checking for updates…";
            if (await updates.CheckForUpdatesAsync() is not { TargetFullRelease: var release } found)
            {
                Say($"Shadr {updates.CurrentVersion} is up to date.");
                return;
            }
            var question = $"Shadr {release.Version} is available. You have {updates.CurrentVersion}.\n\nDownload and install it now? Shadr restarts to finish.";
            if (Say(question, MessageBoxIcon.Information, MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }
            icon.ShowBalloonTip(5000, "Shadr", $"Downloading {release.Version}. Shadr restarts when it's done.", ToolTipIcon.Info);
            IProgress<int> progress = new Progress<int>(percent => item.Text = $"Downloading… {percent}%");
            await updates.DownloadUpdatesAsync(found, progress.Report);
            // Installs once this app exits, then starts the new version.
            updates.WaitExitThenApplyUpdates(release, silent: true, restart: true);
            ExitThread();
        }
        // Whatever went wrong, the version that's running still works.
        catch (Exception e)
        {
            Say($"Shadr could not update. {e.Message}", MessageBoxIcon.Warning);
        }
        finally
        {
            item.Text = "Check for updates";
            item.Enabled = true;
        }
    }

    static DialogResult Say(string message, MessageBoxIcon kind = MessageBoxIcon.Information, MessageBoxButtons buttons = MessageBoxButtons.OK) =>
        MessageBox.Show(message, "Shadr", buttons, kind);

    protected override void ExitThreadCore()
    {
        Brightness.Set(100);
        icon.Dispose();
        base.ExitThreadCore();
    }

    // The exe's own icon, at the size the taskbar shows icons, which grows with the display's scale.
    static Icon AppIcon()
    {
        using var stream = typeof(Tray).Assembly.GetManifestResourceStream("icon.ico")!;
        return new Icon(stream, SystemInformation.SmallIconSize);
    }
}
