# SONORA

**A floating music controller for Windows 11.**  
Control the music already playing on your PC, see album artwork, track progress, and automatically matched lyrics — all in a compact, translucent desktop widget.

[简体中文](README.zh-CN.md) · [Features](#features) · [Requirements](#requirements) · [Build-from-source](#build-from-source) · [Lyrics](#lyrics) · [Roadmap](#roadmap)

> **Project status: Early prototype (v0.1.0).** The source is prepared, but this release has not yet been compiled or runtime-tested on Windows. Some media apps may expose limited metadata or controls.

## Overview

SONORA is designed around the simplicity of a desktop “Now Playing” card. It does not replace your music app or play audio itself. Instead, it connects to the active Windows media session and provides a small, always-available control surface.

## Features

- **System-wide media controls** — play/pause, previous track, and next track through Windows Global System Media Transport Controls (GSMTC).
- **Track information** — title, artist, album, and source app when provided by the media session.
- **Album artwork** — displays artwork supplied by the active media app.
- **Playback progress** — elapsed time, duration, and a seek slider when the source app supports seeking.
- **Automatic lyrics lookup** — searches LRCLIB using track metadata.
- **Synced lyrics** — parses LRC timestamps and updates the current and next lyric lines against playback position.
- **Plain-lyrics fallback** — displays unsynchronized lyrics when timed lyrics are unavailable.
- **Floating desktop window** — draggable, resizable, and optionally always on top.
- **Windows system backdrop** — requests a Windows desktop backdrop, with a dark translucent surface as a fallback.

## Screens and interaction

The main window contains:
1. Album artwork on the left.
2. Track title, artist, and album on the right.
3. A compact lyrics panel showing the current and upcoming line.
4. A playback progress slider and transport controls.
5. A pin toggle to keep the widget above other windows.

## Requirements

- Windows 10 version 2004 (build 19041) or later; Windows 11 recommended.
- .NET 8 SDK.
- Internet connection for LRCLIB lyric lookup.
- A music app that publishes a Windows media session through GSMTC.

## Build from source

```powershell
git clone https://github.com/garynbyyds666-prog/SONORA.git
cd SONORA
dotnet restore .\SONORA.sln
dotnet run --project .\SONORA\SONORA.csproj
```

Open a supported music app and start playback. SONORA reads the current Windows media session; it does not play audio independently.

## Publish a Windows build

```powershell
dotnet publish .\SONORA\SONORA.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

The output is placed in:

`SONORA\bin\Release\net8.0-windows10.0.19041.0\win-x64\publish\`

## Lyrics and privacy

SONORA sends the current track title, artist, and album metadata to the public LRCLIB API to find matching lyrics. It does not need a user account or API key for this lookup. Lyrics availability and matching quality depend on LRCLIB coverage and the metadata exposed by the source app.

No SONORA account, telemetry service, or analytics endpoint is included in this prototype. The app does use an internet connection for lyric lookup.

## Limitations

- GSMTC support varies by application. Some apps do not expose track details, album art, duration, or seek support.
- A lyric match may not exist, or the matched version may differ from the audio version.
- Synced lyric timing depends on the accuracy of the LRCLIB data.
- This is an early prototype and has not yet been validated across different Windows versions and music apps.

## Roadmap

- [ ] Compile and test on Windows 11.
- [ ] Improve lyric line highlighting and scrolling.
- [ ] Add system-tray support and a compact mini mode.
- [ ] Add global keyboard shortcuts.
- [ ] Add configurable themes, opacity, and startup behavior.
- [ ] Add diagnostics for media-session and lyrics lookup issues.

## Tech stack

- C# / .NET 8
- WPF
- Windows Media Control API (GSMTC)
- LRCLIB public API
- Windows DWM backdrop attributes

## Contributing

Bug reports and pull requests are welcome. Please include:
- Windows version
- Music app and version
- Steps to reproduce
- Relevant error messages (remove personal information before sharing)

## License

MIT. See [LICENSE](LICENSE).
