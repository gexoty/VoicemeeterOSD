<div align="center">
  <img src="src/Assets/App.png" alt="VoicemeeterOSD" width="88">
  <h1>VoicemeeterOSD</h1>
  <p><strong>Your sound. Your style. Your OSD.</strong></p>
  <p>
    <img src="https://img.shields.io/badge/Windows-10%2F11_x64-0078D4?style=flat-square" alt="Windows 10/11 x64">
    <a href="https://github.com/gexoty/VoicemeeterOSD/releases"><img src="https://img.shields.io/github/v/release/gexoty/VoicemeeterOSD?include_prereleases&amp;style=flat-square&amp;label=release" alt="Latest release"></a>
    <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-3DA639?style=flat-square" alt="MIT"></a>
    <img src="https://img.shields.io/badge/.NET-10-512BD4?style=flat-square" alt=".NET 10">
    <a href="https://github.com/gexoty/VoicemeeterOSD/actions/workflows/ci.yml"><img src="https://img.shields.io/github/actions/workflow/status/gexoty/VoicemeeterOSD/ci.yml?branch=main&amp;style=flat-square&amp;label=CI" alt="CI"></a>
  </p>
  <p><strong>English</strong> · <a href="README.ru.md">Русский</a></p>
  <p>
    <a href="https://github.com/gexoty/VoicemeeterOSD/releases">Download</a> ·
    <a href="docs/README.md">Documentation</a> ·
    <a href="https://github.com/gexoty/VoicemeeterOSD/issues/new/choose">Report an issue</a>
  </p>
</div>

## About

**VoicemeeterOSD** is a lightweight native Windows application that brings customizable on-screen notifications to Voicemeeter.

Adjust gain, mute your microphone, or change audio channel states and get visual feedback without opening the mixer. The app runs in the system tray, does not interfere with audio processing, and works alongside your existing Voicemeeter setup.

<p align="center">
  <img src="assets/screenshots/appearance-dark.png" alt="VoicemeeterOSD settings in dark mode" width="1000">
</p>

## Features

### 🎨 Five distinct OSD styles

From compact, minimal notifications to a vertical volume display. Pick the look that fits your desktop.

### 🎛️ Make it yours

Customize colors, icons, sizes, opacity, animations and device titles, with a live appearance preview.

### 🖥️ Your monitors, your layout

Choose specific screens, the active-window monitor or the screen under your cursor. Set notification positions per monitor.

### 🔊 Keep track of your channels

Follow Gain, Mute and channel name changes on inputs and outputs. Display Gain in decibels or percent, including a balanced percent model.

### 🌙 At home on your desktop

Light, dark and system themes. English and Russian. Optional startup with Windows and portable settings.

## OSD styles

<table align="center" width="100%">
  <tr>
    <td align="center" valign="middle" width="50%">
      <p><strong>FluentCompact</strong></p>
      <a href="assets/screenshots/fluent-compact.png"><img src="assets/screenshots/fluent-compact.png" alt="FluentCompact OSD" width="160"></a>
    </td>
    <td align="center" valign="middle" width="50%">
      <p><strong>DynamicPill</strong></p>
      <a href="assets/screenshots/dynamic-pill.png"><img src="assets/screenshots/dynamic-pill.png" alt="DynamicPill OSD" width="160"></a>
    </td>
  </tr>
  <tr>
    <td align="center" valign="middle" width="50%">
      <p><strong>UltraMinimal</strong></p>
      <a href="assets/screenshots/ultra-minimal.png"><img src="assets/screenshots/ultra-minimal.png" alt="UltraMinimal OSD" width="160"></a>
    </td>
    <td align="center" valign="middle" width="50%">
      <p><strong>VerticalHud</strong></p>
      <a href="assets/screenshots/vertical-hud.png"><img src="assets/screenshots/vertical-hud.png" alt="VerticalHud OSD" width="160"></a>
    </td>
  </tr>
  <tr>
    <td align="center" valign="middle" colspan="2">
      <p><strong>BorderlessHud</strong></p>
      <a href="assets/screenshots/borderless-hud.png"><img src="assets/screenshots/borderless-hud.png" alt="BorderlessHud OSD" width="160"></a>
    </td>
  </tr>
</table>

## Installation

<p align="center">
  <a href="https://github.com/gexoty/VoicemeeterOSD/releases"><img src="https://img.shields.io/badge/Download-Windows_x64-0078D4?style=for-the-badge" alt="Download from GitHub Releases"></a>
</p>

The first public release, **0.1.0**, is being prepared. Downloads will appear here after publication.

1. Download **Setup** or **Portable** from **Releases** once available.
2. Run Setup, or extract Portable into a convenient folder.
3. Run `VoicemeeterOSD.exe`.
4. Open settings by double-clicking its system tray icon.

### Available builds

| Build | Description |
| --- | --- |
| **Setup** | Installs for the current user. Offers to download .NET 10 Desktop Runtime x64 if needed. |
| **Portable** | Everything included; settings stay beside the app. |

[Installation, updates and checksum verification →](docs/installation.md)

## Requirements

- **Windows 10 22H2 x64 (build 19045) or Windows 11 x64**.
- **Voicemeeter Standard, Banana or Potato**, installed separately.
- **.NET 10 Desktop Runtime x64** for Setup; the installer checks for it and offers installation. Portable already includes the runtime.

## Under the hood

Built with **C#, WPF, .NET 10** and the official **Voicemeeter Remote API**. No Electron, hotkey interception or audio-stream processing: a native app that observes your mixer’s state.

[Read about the architecture →](docs/architecture.md)

## Development

Bug reports, ideas and focused pull requests are welcome. Building from source requires the **.NET 10 SDK** on Windows 10/11 x64.

```powershell
git clone https://github.com/gexoty/VoicemeeterOSD.git
cd VoicemeeterOSD

dotnet build VoicemeeterOSD.sln -c Release -p:Platform=x64
```

[Documentation](docs/README.md) · [Contributing](CONTRIBUTING.md) · [Security](SECURITY.md)

## License

VoicemeeterOSD’s own code is distributed under the [MIT License](LICENSE). Third-party components retain their own terms; see [third-party notices](THIRD-PARTY-NOTICES.md).

Copyright © 2026 gexoty.

---

<div align="center">
  <p>VoicemeeterOSD is an independent third-party project, not an official product of VB-Audio Software.<br>Voicemeeter is distributed under its own license.</p>
  <p><strong>Made with ❤️ by <a href="https://github.com/gexoty">gexoty</a></strong></p>
  <p>If you enjoy the project, give it a star ⭐</p>
</div>
