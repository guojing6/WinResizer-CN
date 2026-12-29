# WinResizer

WinResizer 是一款轻量、便携的 Windows 10/11 x64 工具，基于 WPF 和 .NET Framework 4.8 构建，用于保存、还原以及自动管理窗口的位置与大小。

它支持具有不同 DPI 缩放级别的多显示器环境、可复用的预设、配置方案、全局快捷键、窗口自动调整、按进程和窗口标题匹配，以及忽略窗口规则（用于排除对话框、弹出窗口或其他不应被调整的窗口）。

## 功能

- 保存和还原窗口位置与大小
- 直接将现有窗口及其当前位置与大小捕获到“进程”中
- 自动调整匹配的窗口
- 支持多显示器和混合 DPI
- 可复用的窗口预设
- 多个配置方案
- 全局快捷键
- 按进程和窗口标题匹配
- 用于对话框、弹出窗口及其他例外情况的忽略窗口规则
- 便携配置：配置文件保存在应用程序旁
- 专为 Windows 10/11 x64 设计
- 无需安装

![WinResizer 快捷键](docs/images/Hotkeys.png)

![WinResizer 进程](docs/images/Processes.png)

![WinResizer 忽略窗口](docs/images/Ignored.png)

## 使用方法

1. 运行 `WinResizer.exe`。
2. 打开 **进程** 标签页，配置要管理的窗口或进程。
3. 设置所需的窗口位置和大小，然后保存该条目。
4. 启用 **自动调整**，在匹配的窗口出现时自动还原已保存的位置和大小。
5. 如需手动应用已保存的位置和大小，请为其分配全局快捷键。
6. 使用 **忽略窗口** 标签页将特定窗口排除在自动调整之外，例如应用程序对话框或弹出窗口。

在 **进程** 中，使用 **捕获窗口** 可根据已打开的窗口及其当前位置和大小创建条目。

### 窗口匹配

WinResizer 可以按进程名称匹配窗口，也可以按进程名称和窗口标题匹配。当同一应用程序中只有部分窗口需要调整时，按标题匹配会很有用。

## 便携配置

首次运行时，WinResizer 会在可执行文件旁创建配置文件：

```text
WinResizer.config.json
```

便携版发布 ZIP 有意不包含此文件。因此，将较新版本解压到现有目录时，用户的配置不会被改动。

## 构建

要求：

- Windows x64
- .NET Framework 4.8 开发工具
- Visual Studio 2022 或兼容的 MSBuild

生成生产版 WPF 程序：

```powershell
dotnet build .\src\WinResizer\WinResizer.csproj -c Release -f net48 -p:Platform=x64 -p:PlatformTarget=x64
```

预期的可执行文件：

```text
src\WinResizer\bin\x64\Release\net48\WinResizer.exe
```

解决方案：

```text
WinResizer.sln
```

## 命令行工具

仓库中还包含 `WinResizer.CLI` 源项目。CLI 不包含在标准的 WinResizer 便携版发布包中。

```powershell
WinResizer.CLI.exe resize --help
```

## 上游项目与许可

WinResizer 源自 caoyue 的原始 [WindowResizer](https://github.com/caoyue/WindowResizer) 项目。

WinResizer 依据 MIT 许可证分发。许可与署名信息请参见 `LICENSE` 和 `NOTICE.txt`。
