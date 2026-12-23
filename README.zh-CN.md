# CodeDock

[English](README.md) · **简体中文**

在 Windows 11 上用一列项目卡片切换多个 VS Code 窗口。每个项目保留独立的编辑器、终端和 Claude Code 会话，切换时不用重新加载工作区。**多个窗口共用一个任务栏按钮**，标题跟随当前项目，不影响其他应用的任务栏设置。

![左侧为 CodeDock，中间为会话列表和文件树，右侧为 Claude Code 对话](docs/demo.png)

*按 2560 × 1440、150% 缩放的桌面布局重绘。项目、会话和代码均为虚构示例。左侧选中 atlas-web，底部黑色任务栏只显示一个 atlas-web 窗口按钮。右下角蓝色 VS Code 图标是系统托盘入口，右键菜单中的勾号标明当前项目。项目名是否可见取决于 Windows 的任务栏标签设置。*

## 快速开始

1. 在 Windows 11 上安装 [VS Code 稳定版](https://code.visualstudio.com/Download)，选择 **User Installer（用户安装版）** 并使用默认位置。这个版本从 `%LOCALAPPDATA%\Programs\Microsoft VS Code\Code.exe` 启动编辑器。
2. 从 [Releases](https://github.com/maimaiti057/CodeDock/releases/latest) 下载 Windows 压缩包，解压后运行 `CodeSidebar.exe`。它会管理当前桌面上已打开的 VS Code 窗口，建议先保存工作。程序未签名，发布页提供 SHA-256 校验值。
3. 选择文件夹图标打开一个项目，或用 **＋** 新建空白窗口。可为程序创建独立快捷方式，下次启动会尝试恢复最后使用的项目。
4. 只想切换 VS Code 项目，到这里就可以了。想做出上图的布局，再安装 [Anthropic 的 Claude Code 扩展](https://marketplace.visualstudio.com/items?itemName=anthropic.claude-code)。

从源码构建时，解压源码并运行 `build.cmd`。脚本调用 Windows 自带的 .NET Framework 4.x C# 编译器，输出 `dist\CodeSidebar.exe`，无需 NuGet。

## 手动设置 Vibe Coding 布局

1. 右键单击 VS Code 自带的灰色侧栏，选择**换边**。
2. 在顶部菜单中选择 **查看 → 资源管理器**。

## 日常使用

| 操作 | 结果 |
| --- | --- |
| 单击卡片 | 激活项目窗口，最小化上一个窗口。找不到窗口时打开项目目录 |
| 拖动卡片 | 在组内排序，Esc 取消。托盘菜单同步排列 |
| 悬停并点击归档 | 收入“已归档”，可还原。项目文件和会话都保留 |
| 最小化 / 关闭当前编辑器 | 最小化保留任务栏按钮。关闭后侧栏收进托盘，其他项目留在后台 |
| 右键托盘图标 | 切换项目、查看归档或新建窗口。**全部退出会请求关闭所有受管的 VS Code 窗口**，包括已最小化的窗口 |

## 本地数据与限制

- 只读扫描 `~/.claude/projects` 下的会话文件，识别仍存在的本地工作目录。支持 `CLAUDE_CONFIG_DIR`。会话内容和信任确认仍由 Claude Code 和 VS Code 管理。
- 对没有 CC 历史的窗口，程序还会读取 VS Code 默认用户目录的 `globalStorage/storage.json` 来匹配文件夹。顺序、归档和上次项目路径保存在 `%LOCALAPPDATA%\WinHelperCodeSidebar`。请勿将此目录打包公开。
- 主要适用于本地单文件夹项目。依赖默认窗口标题识别项目。同名目录、自定义标题、多根工作区、远程窗口或 Insiders 可能无法正确匹配。使用 `--no-hide` 启动可保留各窗口的任务栏按钮，需先退出已有侧栏实例。

CodeDock 是独立社区项目，与 Microsoft 和 Anthropic 无隶属关系。

CodeDock 采用 [MIT 许可](LICENSE)。任务栏和托盘图标在启动时从本机 VS Code 读取，读取失败时使用 Windows 通用图标。程序不内置 VS Code 图标，第三方商标归各自权利人所有。
