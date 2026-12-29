<img src="assets/icon.svg" alt="Shadr's icon: a light bulb, half day and half night" width="96">

# Shadr

[![Test](https://github.com/aherrick/Shadr/actions/workflows/test.yml/badge.svg?branch=main)](https://github.com/aherrick/Shadr/actions/workflows/test.yml)

A Windows tray app that takes your screen's brightness beyond what the monitor allows: down to 25% for late-night work, or up to 150% when the sun's in your face.

![The tray menu: the version, six levels from 25% to 150%, Start with Windows, Check for updates and Exit](assets/menu.png)

## Install

You need Windows 10 or later.

1. Get the installer from the [latest release](https://github.com/aherrick/Shadr/releases/latest): `win-x64` for most PCs, `win-arm64` for ARM ones. Windows may warn that it isn't signed: choose **More info**, then **Run anyway**.
2. Shadr starts in the tray, by the clock. If you don't see its light bulb there, click the **^** arrow.
3. Right-click the light bulb and pick a level. Double-click it to go back to 100%.

The menu also starts Shadr with Windows and updates it: **Check for updates** gets the newest release and restarts the app.

## Good to know

- Shadr starts at 100%, and puts the screen back to normal when you exit it.
- Below 100%, a see-through black window covers your main display. Clicks go straight through it.
- Above 100%, the picture gets brighter rather than the monitor's light, so the lightest parts turn white.
- While the screen is dimmed, Windows may hold back notifications, as it takes that window for a full-screen app. To get them anyway, open **Settings > System > Notifications > Turn on do not disturb automatically** and clear **When using an app in full-screen mode**.

## Build and release

You need the .NET 11 SDK (`winget install Microsoft.DotNet.SDK.11`).

```powershell
dotnet run --project Shadr
```

Exit an installed copy first, as only one runs at a time.

To release, push to `main`, then run the **Release** workflow in the Actions tab. It publishes the installers to a GitHub release, where installed copies find their update.

Licensed under the [MIT License](LICENSE).
