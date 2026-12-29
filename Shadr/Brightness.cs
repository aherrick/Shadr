using System.Runtime.InteropServices;

namespace Shadr;

/// <summary>
/// How bright everything on the screen is, where 100% is how it was. It's the color effect Windows has for its own
/// Magnifier: no window is in the way, and Windows takes it off by itself if the app is killed.
/// </summary>
static partial class Brightness
{
    /// <summary>
    /// Says whether it worked, as Windows lets only one app at a time change the colors. Call it from one thread only.
    /// </summary>
    public static bool Set(int percent)
    {
        var light = percent / 100f;
        // Red, green, blue and opacity each stay what they are, with the first three darker or brighter.
        return MagInitialize() && MagSetFullscreenColorEffect(
        [
            light, 0, 0, 0, 0,
            0, light, 0, 0, 0,
            0, 0, light, 0, 0,
            0, 0, 0, 1, 0,
            0, 0, 0, 0, 1,
        ]);
    }

    [LibraryImport("magnification.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool MagInitialize();

    [LibraryImport("magnification.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool MagSetFullscreenColorEffect(float[] effect);
}
