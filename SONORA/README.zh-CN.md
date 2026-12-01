# SONORA

**一款面向 Windows 的桌面悬浮音乐控制器。**

SONORA 以简洁的 Now Playing 卡片为设计方向，可以控制电脑上已经开始播放的音乐，显示歌曲信息、专辑封面、播放进度，并自动在线匹配歌词。

[English](README.md) · [功能介绍](#功能介绍) · [运行环境](#运行环境) · [编译运行](#编译运行) · [歌词与隐私](#歌词与隐私)

> **项目状态：早期原型（v0.1.0）。** 当前源代码尚未在 Windows 环境完成编译和实际运行测试。不同音乐软件提供的媒体信息和控制能力可能不同。

## 项目简介

SONORA 不会取代 Spotify、浏览器或其他音乐软件，也不负责独立播放音频。它通过 Windows 的 Global System Media Transport Controls（GSMTC，系统媒体传输控制）连接当前媒体会话，为桌面提供一个轻量的音乐控制面板。

## 功能介绍

- **系统媒体控制**：播放/暂停、上一首、下一首。
- **歌曲信息**：读取歌曲名、歌手、专辑，以及媒体来源应用（如果应用提供）。
- **专辑封面**：显示当前媒体会话提供的封面。
- **播放进度**：显示已播放时间和总时长；媒体应用支持时可拖动进度条跳转。
- **自动获取歌词**：根据歌曲名、歌手等信息查询 LRCLIB。
- **逐行同步歌词**：解析 LRC 时间戳，根据播放进度更新当前歌词和下一句。
- **普通歌词回退**：没有同步歌词时，尝试显示无时间轴的普通歌词。
- **悬浮窗口**：窗口可拖动、缩放，并支持置顶。
- **Windows 背景效果**：请求系统窗口背景效果，并提供深色半透明背景作为回退。

## 界面组成

1. 左侧：专辑封面。
2. 右侧：歌曲名、歌手和专辑信息。
3. 歌词区域：当前歌词与下一句。
4. 底部：播放进度条、时间和播放控制。
5. 置顶按钮：控制窗口是否始终显示在其他窗口上方。

## 运行环境

- Windows 10 2004（Build 19041）或更高版本，推荐 Windows 11。
- .NET 8 SDK。
- 在线歌词查询需要互联网连接。
- 音乐软件需要提供 Windows GSMTC 媒体会话。

## 编译运行

先安装 [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)，然后在项目根目录打开 PowerShell：

```powershell
dotnet restore .\SONORA.sln
dotnet run --project .\SONORA\SONORA.csproj
```

打开支持 Windows 媒体会话的音乐软件并开始播放。SONORA 会读取当前 Windows 媒体会话，本身不播放音频。

## 发布 Windows 程序

```powershell
dotnet publish .\SONORA\SONORA.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

生成文件位于：

`SONORA\bin\Release\net8.0-windows10.0.19041.0\win-x64\publish\`

## 歌词与隐私

SONORA 会将当前歌曲的标题、歌手和专辑信息发送给公开的 LRCLIB API，以搜索匹配歌词。原型版本不需要用户账号或 API Key。歌词能否匹配取决于 LRCLIB 的曲库覆盖情况，以及音乐软件提供的歌曲元数据。

当前原型没有内置 SONORA 账号、遥测或分析服务。在线歌词查询需要联网。

## 当前限制

- 不同音乐软件对 GSMTC 的支持不同，可能无法提供歌曲信息、封面、总时长或跳转能力。
- 某些歌曲可能没有歌词，或者匹配到的版本与实际播放版本不同。
- 同步歌词的准确性取决于 LRCLIB 提供的时间轴数据。
- 当前版本仍属于早期原型，尚未完成不同 Windows 版本和音乐软件的全面测试。

## 后续计划

- [ ] 在 Windows 11 上完成编译和运行测试。
- [ ] 改进歌词高亮和自动滚动。
- [ ] 增加系统托盘和迷你模式。
- [ ] 增加全局快捷键。
- [ ] 增加主题、透明度和开机启动设置。
- [ ] 增加媒体会话和歌词查询故障诊断。

## 技术栈

- C# / .NET 8
- WPF
- Windows Media Control API（GSMTC）
- LRCLIB 公共 API
- Windows DWM 窗口背景属性

## 参与贡献

欢迎提交 Bug 报告和 Pull Request。反馈问题时请尽量提供 Windows 版本、音乐软件及版本、复现步骤和相关错误信息。公开日志前请先删除个人隐私信息。

## 开源协议

MIT，详见 [LICENSE](LICENSE)。
