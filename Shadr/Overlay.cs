using Microsoft.Win32;

namespace Shadr;

/// <summary>A black window over the whole display, which dims it. Clicks go through to whatever is below.</summary>
sealed class Overlay : Form
{
    public Overlay()
    {
        BackColor = Color.Black;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        Cover();
        SystemEvents.DisplaySettingsChanged += (_, _) => Cover();
    }

    void Cover() => Bounds = Screen.PrimaryScreen!.Bounds;

    // Windows Forms gives a window the focus after all when it's maximized or its TopMost is set, so this one is neither.
    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            // Stays on top, lets clicks through, keeps out of Alt+Tab and never takes the focus.
            const int topMost = 0x8, transparent = 0x20, toolWindow = 0x80, noActivate = 0x8000000;
            var parameters = base.CreateParams;
            parameters.ExStyle |= topMost | transparent | toolWindow | noActivate;
            return parameters;
        }
    }
}
