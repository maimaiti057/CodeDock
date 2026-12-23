<h1 align="center">CodeDock</h1>

<p align="center"><strong>把 VS Code 变成现代 Vibe Coding 工作台</strong><br>
左边切项目，中间选会话，右边和 Agent 对话。代码交给 Agent 写。</p>

<p align="center">
  <a href="https://github.com/maimaiti057/CodeDock/releases/latest"><strong>下载 Windows 11 版</strong></a>　·　
  <a href="README.md">English</a>　·　
  <a href="LICENSE">MIT 开源</a>
</p>

![CodeDock 布局示例，左侧是项目，中间是 Claude Code 会话和文件树，右侧是对话。底部任务栏只显示当前项目，右下角展开托盘菜单。](docs/demo.png)

## 多个项目，一个工作台

| 功能 | 使用体验 |
| --- | --- |
| **任务栏聚合** | 多个 VS Code 窗口共用一个按钮，标题跟随当前项目。 |
| **窗口统一管理** | 切换项目时自动最小化上一个窗口，各自的编辑器和终端保持原样。 |
| **侧栏自动吸附** | 贴在 VS Code 左侧，自动留出位置，随窗口一起最小化和恢复。 |
| **Claude Code 项目自动显示** | 从本地会话历史识别项目，支持拖拽排序和归档，不改动会话。 |
| **一键打开 VS Code** | 点项目卡片打开或切回窗口，点 **＋** 新建窗口。再次启动时恢复上次的项目。 |
| **系统托盘** | 单击图标唤回侧栏，右键直接打开项目或查看归档。 |

## 开始使用

使用默认路径安装 [VS Code 用户版](https://code.visualstudio.com/Download)，解压 [CodeDock Windows 压缩包](https://github.com/maimaiti057/CodeDock/releases/latest)，运行 `CodeSidebar.exe`。

想用图中的会话布局？安装 [Claude Code 扩展](https://marketplace.visualstudio.com/items?itemName=anthropic.claude-code) 后，只需两步。

1. 右键单击 VS Code 自带的灰条，选择**换边**。
2. 在顶部菜单中选择 **查看 → 资源管理器**。

---

[MIT 开源](LICENSE) · 欢迎按自己的工作习惯修改源码，运行 `build.cmd` 即可构建。
