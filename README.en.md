# Codex Dream Skin Manager

[![简体中文][language-badge]](README.md)

> A Windows theme manager for the OpenAI Codex desktop app.

Customize [Codex](https://openai.com/codex) with your own wallpaper, colors, title bar, and input box styles.

## What’s new in v1.0.2

- Updated the skin engine to `1.6.0-beta.4` to fix a compatibility issue that prevented **Start Skin** from responding in newer versions of Codex.
- Restored the native input box width on the New Chat page.
- Smoothed the brightness transition when switching from Home to a task or project with a wide wallpaper.

## Screenshots

<p align="center">
  <img src="Assets/1.png" alt="Overview page" width="100%" />
</p>
<p align="center">
  <img src="Assets/2.png" alt="Theme Management page" width="100%" />
</p>
<p align="center">
  <img src="Assets/3.png" alt="Actions & Logs page" width="100%" />
</p>

## Features

- **Overview** lets you start the skin, switch themes, and preview the current wallpaper.
- **Theme Management** lets you save, switch, edit, delete, and reorder themes. The editor includes 15 settings for theme text, light or dark appearance, safe area, task page mode, Home and task background opacity, accent color, and wallpaper focal point.
- **Actions & Logs** includes engine installation and updates, skin startup, restart, verification, tray controls, closing Codex, restoring the default appearance, and viewing logs.
- The manager remembers its light or dark appearance and adjustable sidebar width.

## Requirements

| Component | Requirement |
| --- | --- |
| Windows | Windows 10 version 1809 or later, or Windows 11 (x64) |
| Codex | [OpenAI Codex](https://openai.com/codex) desktop app from the Microsoft Store |
| Manager runtime | [.NET 8 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0), x64. The .NET 8 Desktop Runtime also works. |
| Skin engine runtime | [Node.js](https://nodejs.org/en/download) 22 or later for Windows x64. Add it to PATH during installation. |

The package includes the Windows App SDK runtime.

## Getting started

The current Windows interface uses Chinese labels. The labels below show what to click.

1. Install Codex and the required runtimes listed above. Fully exit Codex before installing the skin. If an older skin tray app is running, exit it too.
2. Download the Windows x64 ZIP from [GitHub Releases](https://github.com/you20cc/CodexDreamSkinManager/releases) and extract the whole archive. Keep the folder structure and open `CodexDreamSkinManager.exe`.
3. Open **Actions & Logs** (操作与日志), select **Install / Update** (安装 / 更新), and wait for installation to finish.
4. Use the default theme, choose a preset, or create and save your own in **Theme Management** (主题管理).
5. Select **Start Skin** (启动皮肤) to open Codex with the current theme.

### Everyday use

- Select **Start Skin** (启动皮肤) to launch Codex and apply your theme.
- In **Theme Management** (主题管理), choose a wallpaper, adjust its colors or position, and select **Save** (保存).
- After upgrading the manager, exit Codex and the skin tray app, then select **Install / Update** (安装 / 更新) to update the installed engine.
- Select **Restore Official Appearance** (恢复官方外观) to return to the default Codex appearance.

### What Install / Update does

**Install / Update** copies the bundled PowerShell scripts and assets to `%LOCALAPPDATA%\CodexDreamSkin`, configures Codex, and creates desktop and Start menu shortcuts. This step runs offline. Upstream engine releases are available on the [Codex Dream Skin releases page](https://github.com/Fei-Away/Codex-Dream-Skin/releases).

### Pages

| Page | What you can do |
| --- | --- |
| Overview (概览) | See the current theme and wallpaper, then start the skin or open the theme editor. |
| Theme Management (主题管理) | Drag to reorder themes in the library, then edit a theme and select **Save** (保存) or **Save as Theme** (另存主题). |
| Actions & Logs (操作与日志) | Install, start, restart, verify, or restore the skin and see script output and injector logs. |

## Build from source

Install Visual Studio 2022 or later with the **.NET desktop development** workload, along with the .NET 8 SDK. The repository includes the skin engine under `engine/`. The build copies the engine scripts, assets, and presets into the output folder.

1. Open `CodexDreamSkinManager.csproj` or `CodexDreamSkinManager.slnx` in Visual Studio.
2. Select the **Release** configuration and **x64** platform.
3. Build the project.
4. Run `CodexDreamSkinManager.exe` from `bin/x64/Release/net8.0-windows10.0.19041.0/`. Builds that specify the `win-x64` runtime identifier use a `win-x64` subfolder.

## Architecture

The WinUI 3 manager runs PowerShell scripts for engine installation, startup, verification, and restoration. It reads status files to show the current state. The Node.js injector applies the theme CSS in Codex. The engine defaults to port `9335` and selects an available port if needed. The bundled engine version is `1.6.0-beta.4`.

## Repository layout

| Path | Contents |
| --- | --- |
| `App.xaml`, `MainWindow.xaml`, and their code-behind files | App startup and main window |
| `engine/` | Skin engine scripts, assets, presets, and version file |
| `Assets/` | Manager icons and README screenshots |
| `Views/` | Overview, Theme Management, and Actions & Logs pages |
| `Services/` | PowerShell integration, status reading, theme management, and file dialogs |
| `Models/`, `Converters/` | Theme and status models and UI value converters |

## Saved settings

- Manager appearance and sidebar width are saved in `%LOCALAPPDATA%\CodexDreamSkinManager\settings.json`.
- Theme order is saved in `%LOCALAPPDATA%\CodexDreamSkin\gui-theme-order.json`.

## Credits

This WinUI 3 manager builds on [Codex Dream Skin](https://github.com/Fei-Away/Codex-Dream-Skin) and uses its PowerShell engine and Node.js injector.

## License

This project is released under the [MIT License](LICENSE).

[language-badge]: https://img.shields.io/badge/Language-%E7%AE%80%E4%BD%93%E4%B8%AD%E6%96%87-0969da?style=for-the-badge
