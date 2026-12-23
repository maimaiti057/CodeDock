# CodeDock

> 此分支用于实验自动布局。稳定版请看 [main](https://github.com/maimaiti057/CodeDock/tree/main)。

[English](README.md) · **简体中文**

在 Windows 11 上用一列项目卡片切换多个 VS Code 窗口。每个项目保留独立的编辑器、终端和 Claude Code 会话，切换时不用重新加载工作区。**多个窗口共用一个任务栏按钮**，标题跟随当前项目，不影响其他应用的任务栏设置。

![左侧为 CodeDock，中间为会话列表和文件树，右侧为 Claude Code 对话](docs/demo.png)

*按 2560 × 1440、150% 缩放的桌面布局重绘。项目、会话和代码均为虚构示例。左侧选中 atlas-web，底部黑色任务栏只显示一个 atlas-web 窗口按钮。右下角蓝色 VS Code 图标是系统托盘入口，右键菜单中的勾号标明当前项目。项目名是否可见取决于 Windows 的任务栏标签设置。*

## 快速开始

1. 安装 [VS Code 稳定版](https://code.visualstudio.com/)。要使用截图中的聊天和会话列表，再安装 [Anthropic 的 Claude Code 扩展](https://marketplace.visualstudio.com/items?itemName=anthropic.claude-code)。单独管理窗口无需 Claude。
2. 下载源码 ZIP 并解压，双击 `build.cmd`。脚本使用 Windows 的 .NET Framework 4.x C# 编译器，无需 NuGet。若编译失败，在项目目录的 PowerShell 运行 `.\build.cmd` 查看错误。
3. 双击 `dist\CodeSidebar.exe`，建议为它创建一个单独的桌面快捷方式。首次运行会接管已打开的 VS Code 稳定版窗口，建议先保存工作。点文件夹按钮打开项目，点 **＋** 创建空白窗口。
4. 下次启动同一程序会尝试恢复上次项目。程序已运行时，快捷方式会唤醒现有实例。

支持用户安装、系统安装以及 Windows App Paths 登记的 Code.exe。自定义安装路径可在 PowerShell 中指定：

```powershell
$env:CODEDOCK_CODE_EXE = 'D:\Apps\VSCode\Code.exe'
.\dist\CodeSidebar.exe
```

## 导入 CodeDock 配置（可选）

使用 VS Code 的[官方配置文件导入功能](https://code.visualstudio.com/docs/configure/profiles#_import)创建独立的 **CodeDock** 配置。仓库提供的是社区模板。默认启动方式仍沿用 VS Code 原有的配置选择。

1. 在 VS Code 左下角选择 **管理 → 配置文件**。在“新建配置文件”旁展开下拉菜单，选择 **导入配置文件… → 选择文件…**，打开 [CodeDock.code-profile](CodeDock.code-profile)。构建后 `dist` 目录也有相同文件。请使用本地文件，不要复制 GitHub 网页地址。
2. 名称保持 **CodeDock**。检查设置、界面状态和扩展后创建。模板只列出 Anthropic 的 `anthropic.claude-code`，导入时可能从市场安装。若已存在同名配置，请先备份，避免覆盖。切换到新配置，确认扩展已启用。
3. 打开项目，先按下方「首次打开项目」处理信任提示，再按 Ctrl+Shift+E 查看资源管理器。预期会话列表在文件树上方，对话在编辑器标签页打开，活动栏与右侧辅助侧栏默认隐藏。模板不含账号、项目路径、对话、API 配置或其他扩展。
4. 要让 CodeDock 新开的文件夹和空白窗口都使用此配置，**先完成导入**，再在侧栏未运行时从仓库根目录执行：

```powershell
.\dist\CodeSidebar.exe --codedock-profile
```

也可以在快捷方式“目标”中将 ` --codedock-profile` 加在程序路径的结束引号后。已运行的侧栏只会被唤醒，不会切换启动模式。重启前请保存工作，托盘的“全部退出”会关闭所有受管窗口。

该选项仅为新窗口传入 `--profile CodeDock`。VS Code 会记住文件夹与配置文件的关联，名称不存在时会创建空配置。已打开的窗口保持当前配置。如要恢复原设置，在对应窗口切换回 **Default**，以后启动侧栏时去掉参数。

视图位置依赖扩展版本，已有工作区可能覆盖默认值。若会话未出现，可按下面第 2 步移动一次。模板使用左侧主侧栏，不需要再交换左右边栏。

## 授予信任后自动打开 Claude（可选）

在首次打开项目之前，先导入上面的 Profile，再为 **CodeDock** 配置安装配套扩展。Profile 负责视图位置，扩展负责首次打开。只需要布局时，可以跳过扩展。

1. 使用 Windows build 工作流生成的 CodeDock 压缩包，或安装 Node.js 24 后运行 `build-layout.cmd`。后者会通过 npm 下载微软的 VSIX 打包工具。
2. 在 VS Code 中确认当前配置为 **CodeDock**。按 Ctrl+Shift+P 运行 **Extensions: Install from VSIX…**，选择 `CodeDock-Layout.vsix`（本地构建时位于 `dist`）。这是仓库内的[配套扩展](layout-extension/extension.js)，与 Anthropic 的 Claude Code 扩展分开安装。
3. 只对受信任的本地单文件夹项目生效。首次授权后，扩展显示 Sessions 并打开 Claude 标签页。已恢复 Claude 标签页时保留原焦点。可以随时运行 **CodeDock: Open Claude Layout** 重试。若要关闭自动打开，在用户设置中关闭 `codedockLayout.autoOpen`，或禁用配套扩展。

反复使用自己维护的项目时，可在 **Workspaces: Manage Workspace Trust** 中添加一个只存放已审核项目的专用父目录。其子目录将继承 VS Code 信任，包括以后新放入的内容。避免选择磁盘根目录、下载目录或混放陌生仓库的目录。此设置不代替 Claude Code 自己的信任决定。

## 首次打开项目

**如果没有 Claude Code 界面，先看 VS Code 是否处于受限模式。** 导入 Profile 只设置布局和扩展，不会替你信任任何目录。已信任的项目可能跳过其中一步。

1. **VS Code 工作区信任。** 核对提示中的目录和代码来源。只有确认安全时，才选择信任该文件夹的作者，无需连同父目录一起信任。如果之前选择了受限模式，按 Ctrl+Shift+P，运行 **Workspaces: Manage Workspace Trust**（管理工作区信任）重新检查。当前 Claude Code 扩展在受限模式下不会启动。参见 [VS Code 工作区信任](https://code.visualstudio.com/docs/editing/workspaces/workspace-trust)。
2. **Claude Code 文件夹信任。** 打开 Claude Code 后，可能还有一个标题为 Visual Studio Code 的 Windows 原生对话框，正文为 **Trust this folder in Claude Code?**。请再次确认目录。选择 **Trust folder** 才允许 Claude 在该目录工作，不确定时选择 **Don’t trust**。如果编辑器无法点击，重新单击 CodeDock 中对应的项目卡片，可将待处理的弹窗带回前台。
3. **检查会话列表。** 确认当前 Profile 已启用 Anthropic 的扩展。新项目可能还没有会话，先打开 Claude Code 编辑器标签页。若能打开对话但看不到 Sessions，再按下面第 2 步调整视图。

## 手动还原示例图布局

以下操作只需在你使用的 VS Code 配置文件中手动调整。CodeDock 不会改写 VS Code 设置或项目文件。操作前可先[创建独立配置文件](https://code.visualstudio.com/docs/configure/profiles)。

1. **让对话在编辑器中打开。** 在设置中搜索 `claudeCode.preferredLocation`，选择 **Editor tab**。若编辑 JSON，对应值是 `"panel"`。
2. **把会话放到文件树上方。** 按 Ctrl+Shift+E 打开资源管理器。按 Ctrl+Shift+P，运行 **View: Open View…**，搜索 **Claude Code: Sessions**。按住会话视图的标题栏，拖到资源管理器中文件树的上方，看到高亮后松开。也可以用 **View: Move View** 选择目标。向下拖两者之间的分隔线，让文件树只占底部一小块。
3. **把资源管理器留在左边。** 在“视图 → 外观”中显示辅助侧栏。将整个资源管理器移到辅助侧栏，再把主侧栏移到右侧。两栏始终位于相反方向，最终辅助侧栏在左，显示会话和文件树。
4. **收起右侧。** 按 Ctrl+B 隐藏右边的主侧栏。确认左边的会话仍可见，再按需隐藏活动栏。若左侧消失，用 Ctrl+Alt+B 重新显示辅助侧栏。不同版本的菜单翻译可能略有区别。

如果资源管理器原本就在左侧主侧栏，也可以直接保留它，隐藏右侧的辅助侧栏即可。两种方式都能得到相似的画面。已有工作区可能单独记住边栏的展开状态。拖错位置可运行 **View: Reset View Locations**，这会重置所有视图位置。参见 [VS Code 布局指南](https://code.visualstudio.com/docs/configure/custom-layout)。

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
