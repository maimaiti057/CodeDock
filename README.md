<h1 align="center">CodeDock</h1>

<p align="center"><strong>A modern vibe coding workspace for VS Code</strong><br>
Switch projects on the left, pick a session in the middle, and chat with your agent on the right. Let the agent write the code.</p>

<p align="center">
  <a href="https://github.com/maimaiti057/CodeDock/releases/latest"><strong>Download for Windows 11</strong></a> ·
  <a href="README.zh-CN.md">简体中文</a> ·
  <a href="LICENSE">MIT License</a>
</p>

![CodeDock layout with projects on the left, Claude Code sessions and files in the middle, chat on the right, one taskbar button and an open tray menu.](docs/demo.png)

## Multiple projects, one workspace

| Feature | How it works |
| --- | --- |
| **One taskbar button** | All VS Code windows share a button named after the active project. |
| **Automatic window management** | Switch projects and the previous window minimizes. Each project keeps its editors and terminals open. |
| **Docked sidebar** | CodeDock makes room on the left of VS Code and minimizes or restores with it. |
| **Claude Code projects** | Projects appear automatically from local session history. Drag to reorder. Archiving leaves sessions intact. |
| **One-click launch** | Click a project to open or focus it. Click **+** for a new window. Relaunch CodeDock to resume your last project. |
| **System tray** | Click the icon to bring back the sidebar. Right-click to open a project or browse the archive. |

## Get started

Install [VS Code with the User Installer](https://code.visualstudio.com/Download) in its default location. Extract the [CodeDock Windows ZIP](https://github.com/maimaiti057/CodeDock/releases/latest) and run `CodeSidebar.exe`. The app interface is in Chinese.

For the layout shown above, install [Claude Code](https://marketplace.visualstudio.com/items?itemName=anthropic.claude-code) and follow two steps.

1. Right-click the gray bar in VS Code’s built-in sidebar and move the sidebar to the opposite side.
2. Choose **View → Explorer** from the top menu.

---

[MIT License](LICENSE) · Customize the source to fit your workflow and run `build.cmd` to build your version.
