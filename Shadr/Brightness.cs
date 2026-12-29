using System.Runtime.InteropServices;

namespace Shadr;

/// <summary>
/// How bright the display is, where 100% is how it was. A black window dims it below that, and the graphics card's gamma
/// ramp brightens it above.
/// </summary>
sealed partial class Brightness : IDisposable
{
    // A ramp has how bright each shade from 0 to 255 comes out: first those of red, then of green and of blue.
    const int Shades = 256;

    readonly Overlay overlay = new();
    readonly ushort[] normal = Ramp(100);

    public Brightness()
    {
        // When the display can't tell, this leaves it at an even ramp.
        using var screen = Graphics.FromHwnd(0);
        GetDeviceGammaRamp(screen.GetHdc(), normal);
    }

    public void Set(int percent)
    {
        SetRamp(percent > 100 ? Ramp(percent) : normal);
        overlay.Opacity = 1 - percent / 100.0;
        overlay.Visible = percent < 100;
    }

    /// <summary>Puts the display back. Windows would keep the ramp after the app is gone.</summary>
    public void Dispose()
    {
        SetRamp(normal);
        overlay.Dispose();
    }

    static ushort[] Ramp(int percent) =>
        [.. Enumerable.Range(0, 3 * Shades).Select(i => (ushort)Math.Min(i % Shades * 256 * percent / 100, ushort.MaxValue))];

    static void SetRamp(ushort[] ramp)
    {
        using var screen = Graphics.FromHwnd(0);
        SetDeviceGammaRamp(screen.GetHdc(), ramp);
    }

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetDeviceGammaRamp(nint screen, [Out] ushort[] ramp);

    [LibraryImport("gdi32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetDeviceGammaRamp(nint screen, ushort[] ramp);
}
