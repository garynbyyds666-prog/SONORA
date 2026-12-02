SONORA

A Modern Windows Desktop Music Controller
一个现代化的 Windows 桌面音乐控制器

SONORA is a lightweight desktop music controller for Windows. It provides a clean interface for controlling media playback, viewing track information, displaying album artwork, and synchronizing lyrics.

SONORA 是一款面向 Windows 的轻量级桌面音乐控制器，提供简洁直观的操作界面，支持媒体播放控制、歌曲信息展示、专辑封面显示和歌词同步。

---

✨ Features | 功能特性

🎵 Media Control | 媒体控制
- Control currently playing media on Windows.
- Play and pause music.
- Skip to the previous or next track.

控制 Windows 当前正在播放的媒体，支持播放、暂停、上一首和下一首。

🎧 Track Information | 歌曲信息
- Display song titles.
- Display artist and album information.
- Show album artwork when available.

显示歌曲名称、艺术家、专辑信息以及可用的专辑封面。

 📝 Synchronized Lyrics | 同步歌词
- Automatically retrieve online lyrics through LRCLIB.
- Support LRC timed lyrics when available.
- Display lyrics alongside music playback.

通过 LRCLIB 在线获取歌词，在有时间轴数据时显示同步歌词。

 🖥️ Floating Window | 悬浮窗口
- Movable window.
- Resizable interface.
- Always-on-top mode.

支持窗口拖动、自由调整大小和置顶显示。

---

🛠️ Technology Stack | 技术栈

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET 8 | Application framework |
| WPF | Desktop user interface |
| GSMTC | Windows media session integration |
| LRCLIB API | Online lyrics retrieval |
| GitHub Actions | Automated building |

---

💻 System Requirements | 系统要求

- Windows 10 / Windows 11
- 64-bit Windows (x64)
- Internet connection for online lyrics

运行要求：

- Windows 10 / Windows 11
- 64 位 Windows 系统
- 在线获取歌词需要网络连接

---

🚀 Installation | 安装方法

1. Open the SONORA GitHub repository.
2. Go to the Actions page.
3. Open the latest successful build.
4. Download the `SONORA-win-x64` artifact.
5. Extract the ZIP archive.
6. Run `SONORA.exe`.

安装步骤：

1. 打开 SONORA 的 GitHub 仓库。
2. 进入 Actions 页面。
3. 打开最新一次成功的构建记录。
4. 下载 `SONORA-win-x64` 文件。
5. 解压 ZIP 压缩包。
6. 双击运行 `SONORA.exe`。

---

🎮 Usage | 使用说明

1. Launch SONORA.
2. Start playing music using a compatible Windows media application.
3. SONORA will attempt to detect the active media session.
4. Use the controls to manage playback.
5. View song information and available lyrics.

使用方法：

1. 启动 SONORA。
2. 使用兼容 Windows 系统媒体控制的播放器播放音乐。
3. SONORA 将尝试识别当前媒体会话。
4. 使用界面上的按钮控制音乐。
5. 查看歌曲信息和可用歌词。

------------------------


📁 Project Structure | 项目结构

SONORA/
├── SONORA/
│   ├── MainWindow.xaml
│   ├── MainWindow.xaml.cs
│   ├── SONORA.csproj
│   └── ...
├── .github/
│   └── workflows/
└── README.md





------------------------

🗺️ Roadmap | 开发计划

Improve media session detection
Improve lyrics synchronization
Enhance album artwork support
Improve UI animations
Add customization options
Improve stability and performance

未来开发计划：

优化媒体会话识别
改进歌词同步
增强专辑封面支持
优化界面动画
增加个性化设置
提高稳定性和运行性能

------------------------


🤝 Contributing | 参与贡献

Contributions, bug reports, and feature suggestions are welcome.

欢迎提交代码、反馈问题以及提出功能建议。

You can open an Issue or submit a Pull Request to contribute to the project.

你可以通过创建 Issue 或提交 Pull Request 参与项目改进。

------------------------



SONORA

**Your Music, Your Space.**

**让音乐回归简单。**
