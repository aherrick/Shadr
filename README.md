<img src="assets/icon.svg" alt="Shadr's icon: a light bulb, half day and half night" width="96">

# Shadr

[![Test](https://github.com/aherrick/Shadr/actions/workflows/test.yml/badge.svg?branch=main)](https://github.com/aherrick/Shadr/actions/workflows/test.yml)

A Windows tray app that takes your screen's brightness beyond what the monitor allows: down to 25% for late-night work, or up to 150% when the sun's in your face.

![The tray menu: the version, six levels from 25% to 150%, Start with Windows, Check for updates and Exit](assets/menu.png)

## Install

You need Windows 10 or later, and nothing else: the installer brings its own .NET.

1. Get the installer from the [latest release](https://github.com/aherrick/Shadr/releases/latest): `win-x64` for most PCs, `win-arm64` for ARM ones. Windows may warn that it isn't signed: choose **More info**, then **Run anyway**.
2. Shadr starts in the tray, by the clock. If you don't see its light bulb there, click the **^** arrow.
3. Right-click the light bulb and pick a level. Double-click it to go back to 100%.

The menu also starts Shadr with Windows and updates it: **Check for updates** gets the newest release and restarts the app.

## Good to know

- Shadr starts at 100%, and puts the screen back to normal when you exit it.
- It changes the picture on every display, not the monitors' own light. So above 100%, the lightest parts turn white.
- Windows lets only one app at a time change the screen's colors. While another one does, such as Magnifier or f.lux, Shadr can't, and tells you so.

## Build and release

To build it yourself, you need the .NET 11 SDK (`winget install Microsoft.DotNet.SDK.11`).

```powershell
dotnet run --project Shadr
```

Exit an installed copy first, as only one runs at a time.

To release, push to `main`, then run the **Release** workflow in the Actions tab. It publishes the installers to a GitHub release, where installed copies find their update.

Licensed under the [MIT License](LICENSE).
