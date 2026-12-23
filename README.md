# CodeDock

> Experimental automatic layout. For the stable version, see [main](https://github.com/maimaiti057/CodeDock/tree/main).

**English** · [简体中文](README.zh-CN.md)

Keep several VS Code windows open on Windows 11 and switch projects from a narrow dock on the left. Each folder keeps its own editor, terminals and Claude Code sessions. **One taskbar button follows the active project** without changing how Windows groups other apps.

![Three projects in CodeDock, Claude sessions above the file tree, and a single atlas-web button on the dark Windows taskbar](docs/demo.png)

*Illustration based on a 2560 × 1440 desktop at 150% scaling. All projects and conversations are fictional. The selected atlas-web card matches the single taskbar button. The blue VS Code icon at the bottom right opens the tray menu, where a check marks the active project. Windows must show taskbar labels for the name to be visible. CodeDock currently has a Chinese interface.*

## Get started

1. Install [VS Code Stable](https://code.visualstudio.com/). For the chat and sessions shown above, add [Claude Code by Anthropic](https://marketplace.visualstudio.com/items?itemName=anthropic.claude-code). Window switching works without Claude.
2. Extract the source ZIP. Run `build.cmd` in the extracted folder. It uses the Windows .NET Framework 4.x C# compiler and needs no NuGet packages. To see compiler errors, run `.\build.cmd` in PowerShell.
3. Save any work in VS Code. Launch `dist\CodeSidebar.exe` and optionally create a separate shortcut to it. CodeDock manages existing Stable windows too. Click the folder icon to open a project or **+** for an empty window.
4. Launching CodeDock again brings back the last project. If the dock is already running, the shortcut wakes that instance.

CodeDock checks per-user and system installations and Windows App Paths. For a custom install, set the executable path before starting CodeDock:

```powershell
$env:CODEDOCK_CODE_EXE = 'D:\Apps\VSCode\Code.exe'
.\dist\CodeSidebar.exe
```

## Import the optional CodeDock profile

Use the [VS Code Profiles importer](https://code.visualstudio.com/docs/configure/profiles#_import) to create a separate **CodeDock** profile from this community template. The normal launcher leaves profile selection to VS Code.

1. In VS Code, open **Manage → Profiles**. Use the arrow next to **New Profile**, choose **Import Profile… → Select File…**, and open [CodeDock.code-profile](CodeDock.code-profile) from your local checkout or the built `dist` folder.
2. Keep the name **CodeDock**. Review Settings, UI State and Extensions, then create the profile. The only listed extension is Anthropic’s `anthropic.claude-code`. VS Code may install it from the Marketplace. Back up any existing profile with this name first. Switch to CodeDock and check that the extension is enabled.
3. Open a folder, review the trust prompts below, then press Ctrl+Shift+E. Look for Sessions above the file tree, Claude chats in editor tabs, and the Activity Bar and right Secondary Side Bar hidden by default. No accounts, project paths, chats, provider settings or other extensions are included.
4. To use this profile for new folders and empty windows, **import it first**. With the dock stopped, run from the repository root:

```powershell
.\dist\CodeSidebar.exe --codedock-profile
```

For a shortcut, append ` --codedock-profile` after the closing quote of the executable path. Launching a second instance only wakes the running dock. Save your work before restarting. Exit all in the tray closes all managed windows.

This passes `--profile CodeDock` only to new windows. VS Code remembers folder associations and creates an empty profile if the name is missing. Existing windows keep their current profile. To revert, switch the folder back to **Default** in VS Code and omit the flag on subsequent launches.

View placement can vary by extension version and saved workspace state. If Sessions is missing, follow step 2 below. The template keeps Explorer in the left Primary Side Bar, so you can skip the sidebar swap.

## Open Claude after trust is granted (optional)

Import the profile first, then install the companion in **CodeDock** before opening a project. The profile positions views. The optional companion opens them on first use.

1. Download the CodeDock artifact from the Windows build workflow, or run `build-layout.cmd` with Node.js 24. This downloads Microsoft's VSIX packager through npm.
2. With **CodeDock** active, run **Extensions: Install from VSIX…** from Ctrl+Shift+P. Choose `CodeDock-Layout.vsix` (in `dist` for local builds). This [companion](layout-extension/extension.js) is separate from the Anthropic extension.
3. On first use of a trusted local single-folder workspace, the companion shows Sessions and opens Claude in an editor tab. It leaves restored Claude tabs focused as they were. Run **CodeDock: Open Claude Layout** to retry. Turn off `codedockLayout.autoOpen` in user settings or disable the companion to opt out.

For repositories you maintain, **Workspaces: Manage Workspace Trust** lets you add a dedicated parent directory containing only reviewed projects. All children inherit VS Code trust, including future additions. Avoid drive roots, Downloads and mixed folders. This does not grant Claude Code folder trust.

## First time opening a folder

**If Claude Code is missing, check for Restricted Mode first.** Importing a profile grants no folder permissions. Previously trusted folders may skip one or both prompts.

1. **VS Code Workspace Trust.** Check the path and source of the code. Trust the authors only for a folder you have reviewed. You do not need to trust the parent directory. If you chose Restricted Mode, press Ctrl+Shift+P and run **Workspaces: Manage Workspace Trust** to review the decision. The current Claude Code extension does not activate in Restricted Mode. See [Workspace Trust](https://code.visualstudio.com/docs/editing/workspaces/workspace-trust).
2. **Claude Code folder trust.** Opening Claude Code can trigger a second native Windows dialog titled Visual Studio Code asking **Trust this folder in Claude Code?** Review the folder again. Choose **Trust folder** to let Claude work there or **Don’t trust** if unsure. If the editor appears blocked, click the project card again to bring its pending dialog forward.
3. **Check Sessions.** Make sure the Anthropic extension is enabled in the active profile. A new folder may have no sessions yet. Open Claude Code in an editor tab. If chat opens but the Sessions view is missing, follow step 2 below.

## Recreate the layout manually

These are manual steps in your current [VS Code profile](https://code.visualstudio.com/docs/configure/profiles). CodeDock leaves VS Code settings and project files alone.

1. **Open Claude in an editor tab.** Search Settings for `claudeCode.preferredLocation` and select **Editor tab**. The JSON value is `"panel"`.
2. **Put sessions above the file tree.** Press Ctrl+Shift+E for Explorer. Press Ctrl+Shift+P, run **View: Open View…** and find **Claude Code: Sessions**. Drag the Sessions view header above the file tree in Explorer. Release when the drop zone highlights. Alternatively, use **View: Move View**. Drag the divider down to leave a small area for files.
3. **Keep Explorer on the left.** Under **View → Appearance**, show the Secondary Side Bar. Move the entire Explorer container into it, then move the Primary Side Bar to the right. The two bars always sit on opposite sides.
4. **Hide the right side.** Press Ctrl+B to hide the right-hand Primary Side Bar. Keep Sessions visible on the left. Optionally hide the Activity Bar. Ctrl+Alt+B toggles the Secondary Side Bar if you need it back.

A simpler alternative is to keep Explorer in the left Primary Side Bar and hide the right Secondary Side Bar. Existing workspaces may remember different visibility settings. **View: Reset View Locations** resets all view positions. See the [VS Code layout guide](https://code.visualstudio.com/docs/configure/custom-layout).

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
