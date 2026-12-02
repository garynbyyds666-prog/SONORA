# SONORA

### 一款现代化的 Windows 桌面音乐控制器

**让音乐拥有自己的空间。**

SONORA 是一款专为 Windows 设计的轻量级桌面音乐控制器，提供简洁直观的操作界面，帮助用户管理音乐播放、查看歌曲信息、展示专辑封面以及欣赏同步歌词。

---

## 功能特性

### 🎵 音乐控制
- 识别并控制 Windows 当前正在播放的媒体。
- 支持播放与暂停。
- 支持上一首和下一首切换。

### 🎧 歌曲信息
- 显示歌曲名称。
- 显示艺术家和专辑信息。
- 在有可用数据时展示专辑封面。

### 📝 同步歌词
- 通过 LRCLIB 在线获取歌词。
- 支持带有时间轴信息的 LRC 歌词。
- 播放音乐时同步展示歌词。

### 🖥️ 桌面悬浮窗口
- 可以自由拖动音乐控制窗口。
- 支持调整窗口大小。
- 支持窗口始终置顶。

---

## 技术架构

| 技术 | 用途 |
|---|---|
| C# | 主要开发语言 |
| .NET 8 | 应用程序运行框架 |
| WPF | 桌面用户界面 |
| GSMTC | Windows 媒体会话集成 |
| LRCLIB API | 在线歌词获取 |
| GitHub Actions | 自动化构建 |

---

## 系统要求

- Windows 10 或 Windows 11
- 64 位 Windows 系统（x64）
- 在线获取歌词需要网络连接

---

## 安装方法

### 使用 Windows 安装程序

1. 打开 SONORA 的 GitHub 仓库。
2. 进入 Releases（版本发布）页面。
3. 下载最新版本的 `SONORA-Setup-win-x64.exe`。
4. 双击运行安装程序。
5. 按照安装向导完成安装。

### 使用便携版

1. 打开 GitHub Actions 页面。
2. 找到最新一次成功的 Windows 构建记录。
3. 下载 `SONORA-win-x64` 文件。
4. 解压 ZIP 压缩包。
5. 运行 `SONORA.exe`。

---

## 使用说明

1. 在 Windows 系统中启动 SONORA。
2. 使用兼容 Windows 系统媒体控制的播放器播放音乐。
3. SONORA 将尝试识别当前活动的媒体会话。
4. 使用界面上的按钮管理音乐播放。
5. 查看可用的歌曲信息和同步歌词。

---

## 项目结构

```text
SONORA/
├── .github/
│   └── workflows/
│       └── windows-build.yml
├── installer/
│   └── SONORA.iss
├── SONORA/
│   ├── SONORA.sln
│   └── SONORA/
│       ├── App.xaml
│       ├── App.xaml.cs
│       ├── MainWindow.xaml
│       ├── MainWindow.xaml.cs
│       ├── SONORA.csproj
│       └── app.manifest
├── README.md
└── README.zh-CN.md
```

---

## 未来开发计划

- [ ] 优化媒体会话识别。
- [ ] 提高歌词同步准确度。
- [ ] 改进专辑封面展示。
- [ ] 优化用户界面动画。
- [ ] 增加更多个性化设置。
- [ ] 提高软件整体稳定性和运行性能。

---

## 参与贡献

欢迎所有开发者和用户参与 SONORA 项目的改进。

如果你发现了问题，或者有新的功能建议，可以通过创建 Issue 或提交 Pull Request 来参与项目建设。

---

## 开源许可

本项目的开源许可信息请查看仓库中的 `LICENSE` 文件。

---

<div align="center">

# SONORA

**Your Music. Your Space.**

**让音乐拥有自己的空间。**

</div>

# SONORA

### A Modern Windows Desktop Music Controller

**Your Music. Your Space.**

SONORA is a lightweight desktop music controller designed for Windows. It provides a clean and intuitive interface for managing media playback, viewing track information, displaying album artwork, and enjoying synchronized lyrics.

---

## Features

### 🎵 Media Control
- Control currently playing media on Windows.
- Play and pause music.
- Skip to the previous or next track.

### 🎧 Track Information
- Display song titles.
- Display artist and album information.
- Show album artwork when available.

### 📝 Synchronized Lyrics
- Automatically retrieve online lyrics through LRCLIB.
- Support timestamped LRC lyrics when available.
- Display lyrics alongside music playback.

### 🖥️ Floating Window
- Move the music controller freely around the desktop.
- Resize the application window.
- Keep the window always on top.

---

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET 8 | Application framework |
| WPF | Desktop user interface |
| GSMTC | Windows media session integration |
| LRCLIB API | Online lyrics retrieval |
| GitHub Actions | Automated builds |

---

## System Requirements

- Windows 10 or Windows 11
- 64-bit Windows system (x64)
- Internet connection for online lyrics retrieval

---

## Installation

### Using the Windows Installer

1. Open the SONORA GitHub repository.
2. Visit the Releases page.
3. Download the latest `SONORA-Setup-win-x64.exe`.
4. Run the installer.
5. Follow the installation instructions.

### Using the Portable Version

1. Open the GitHub Actions page.
2. Find the latest successful Windows build.
3. Download the `SONORA-win-x64` artifact.
4. Extract the ZIP archive.
5. Run `SONORA.exe`.

---

## Usage

1. Launch SONORA on Windows.
2. Start playing music in a compatible Windows media application.
3. SONORA will attempt to detect the active media session.
4. Use the playback controls to manage your music.
5. View available track information and synchronized lyrics.

---

## Project Structure

```text
SONORA/
├── .github/
│   └── workflows/
│       └── windows-build.yml
├── installer/
│   └── SONORA.iss
├── SONORA/
│   ├── SONORA.sln
│   └── SONORA/
│       ├── App.xaml
│       ├── App.xaml.cs
│       ├── MainWindow.xaml
│       ├── MainWindow.xaml.cs
│       ├── SONORA.csproj
│       └── app.manifest
├── README.md
└── README.zh-CN.md
```

---

## Roadmap

- [ ] Improve media session detection.
- [ ] Improve lyrics synchronization accuracy.
- [ ] Enhance album artwork support.
- [ ] Improve user interface animations.
- [ ] Add more customization options.
- [ ] Improve overall stability and performance.

---

## Contributing

Contributions, bug reports, and feature suggestions are welcome.

If you encounter a problem or have an idea for improvement, feel free to open an Issue or submit a Pull Request.

---

## License

See the `LICENSE` file in this repository for licensing information.

---

<div align="center">

# SONORA

**Your Music. Your Space.**

*A simpler way to experience music on Windows.*

</div>
