# CodeDock

**English** · [简体中文](README.zh-CN.md)

Keep several VS Code windows open on Windows 11 and switch projects from a narrow dock on the left. Each folder keeps its own editor, terminals and Claude Code sessions. **One taskbar button follows the active project** without changing how Windows groups other apps.

![Three projects in CodeDock, Claude sessions above the file tree, and a single atlas-web button on the dark Windows taskbar](docs/demo.png)

*Illustration based on a 2560 × 1440 desktop at 150% scaling. All projects and conversations are fictional. The selected atlas-web card matches the single taskbar button. The blue VS Code icon at the bottom right opens the tray menu, where a check marks the active project. Windows must show taskbar labels for the name to be visible. CodeDock currently has a Chinese interface.*

## Get started

1. On Windows 11, install [VS Code Stable](https://code.visualstudio.com/Download) using the **User Installer** and its default location. This release starts the editor from `%LOCALAPPDATA%\Programs\Microsoft VS Code\Code.exe`.
2. Download the Windows ZIP from [Releases](https://github.com/maimaiti057/CodeDock/releases/latest), extract it and run `CodeSidebar.exe`. Save your work first. The dock manages existing VS Code windows too. The executable is unsigned. Check the SHA-256 digest on the release page.
3. Click the folder icon to open a project or **+** for an empty window. Create a separate shortcut to the executable to resume the last project on your next launch.
4. Project switching works without Claude. For the layout above, install [Claude Code by Anthropic](https://marketplace.visualstudio.com/items?itemName=anthropic.claude-code).

To build from source, extract the source archive and run `build.cmd`. It uses the Windows .NET Framework 4.x C# compiler and writes `dist\CodeSidebar.exe`. No NuGet packages are required.

## Set up a Vibe Coding layout by hand

1. Right-click the gray bar in VS Code’s built-in sidebar and move the sidebar to the opposite side.
2. In the top menu, select **View → Explorer**.

## Controls

| Action | Result |
| --- | --- |
| Click a card | Focus that window and minimize the previous one, or open the folder if needed |
| Drag a card | Reorder its group and the tray list. Press Esc to cancel |
| Hover and archive | Move the project to 已归档 (Archived). Restore it there. Files and sessions stay intact |
| Minimize / close the editor | Minimize keeps the taskbar button. Closing sends the dock to the tray and leaves other projects running |
| Right-click the tray icon | Switch projects, browse archives or open a window. **全部退出 (Exit all) requests closure of every managed VS Code window**, including minimized windows |

## Local data and limits

- CodeDock reads local session files under `~/.claude/projects` to discover working folders. It respects `CLAUDE_CONFIG_DIR`. Claude Code and VS Code handle conversations and trust prompts.
- To identify folders without Claude history, CodeDock also reads the default VS Code user profile’s `globalStorage/storage.json`. Order, archive membership and the last project path live in `%LOCALAPPDATA%\WinHelperCodeSidebar`. Keep that folder private.
- Best suited to local, single-folder projects with standard window titles. Duplicate folder names, custom titles, multi-root workspaces, remote sessions and Insiders may prevent accurate matching. To keep individual taskbar buttons, exit the running dock first and start it with `--no-hide`.

CodeDock is an independent community project, unaffiliated with Microsoft or Anthropic.

CodeDock is released under the [MIT License](LICENSE). The taskbar and tray use the local VS Code executable’s icon at runtime, with a generic Windows fallback. No editor icon is bundled with the executable. Third-party trademarks remain with their owners.
