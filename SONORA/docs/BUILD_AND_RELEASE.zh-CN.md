# SONORA 自动编译与发布

仓库包含 GitHub Actions 工作流：`.github/workflows/windows-build.yml`。

## 自动编译

将项目文件上传到 GitHub 的 `main` 分支后，工作流会在 GitHub-hosted Windows runner 上：

1. 安装 .NET 8 SDK
2. Restore NuGet packages
3. 使用 `win-x64`、self-contained 和 single-file 参数发布
4. 将 `SONORA-win-x64.zip` 保存为 Actions Artifact

在 GitHub 仓库的 **Actions** 页面打开最近一次 `Build SONORA for Windows` 运行记录，即可下载构建产物。Artifact 默认保留 30 天。

## 发布 GitHub Release

当源代码已经上传并且工作流成功运行后，在仓库根目录创建并推送版本标签：

```powershell
git tag v0.1.0
git push origin v0.1.0
```

工作流会再次构建 Windows x64 程序，并将 `SONORA-win-x64.zip` 附加到对应的 GitHub Release。

## 注意

- 当前源代码仍属于早期原型，尚未完成真实 Windows 设备上的人工验收。
- GitHub Actions 构建成功只代表编译/发布流程通过，不等同于所有音乐软件兼容性测试通过。
- 当前工作流构建 Windows x64。ARM64 可在后续单独增加。
