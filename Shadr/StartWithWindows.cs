using Microsoft.Win32;

namespace Shadr;

/// <summary>
/// Whether Windows starts the app when the user signs in: a value under their own Run key that names this exe, which needs
/// no administrator. After the exe moves, turn it off and on again.
/// </summary>
static class StartWithWindows
{
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string Name = "Shadr";

    static string Command => $"\"{Environment.ProcessPath}\"";

    public static bool IsOn
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return string.Equals(key?.GetValue(Name) as string, Command, StringComparison.OrdinalIgnoreCase);
        }
    }

    public static void Set(bool on)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (on)
        {
            key.SetValue(Name, Command);
        }
        else
        {
            key.DeleteValue(Name, throwOnMissingValue: false);
        }
    }

    /// <summary>Turns it off for this exe, and leaves another copy's alone.</summary>
    public static void Forget()
    {
        if (IsOn)
        {
            Set(false);
        }
    }
}
