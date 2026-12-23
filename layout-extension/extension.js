const vscode = require('vscode');

function activate(context) {
  const { workspace, window, commands, extensions } = vscode;
  const key = 'layoutShown.v1';
  let busy = false;
  async function open(manual = false) {
    const folders = workspace.workspaceFolders;
    if (!workspace.isTrusted || folders?.length !== 1 || folders[0].uri.scheme !== 'file') {
      if (manual) window.showInformationMessage('CodeDock needs a trusted, local single-folder workspace.');
      return;
    }
    if (busy || (!manual && (context.workspaceState.get(key) ||
        workspace.getConfiguration('codedockLayout').inspect('autoOpen')?.globalValue === false))) return;
    const claude = extensions.getExtension('anthropic.claude-code');
    if (!claude) {
      if (manual) window.showInformationMessage('Enable Claude Code by Anthropic in this profile first.');
      return;
    }
    busy = true;
    try {
      await claude.activate();
      if (!workspace.isTrusted) return;
      const existing = window.tabGroups.all.some(group =>
        group.tabs.some(tab => tab.input?.viewType?.endsWith('claudeVSCodePanel')));
      if (!existing || manual) await commands.executeCommand('claudeVSCodeSessionsList.focus');
      if (!existing && workspace.isTrusted) await commands.executeCommand('claude-vscode.editor.open');
      await context.workspaceState.update(key, true);
    } catch (error) {
      console.warn('CodeDock layout unavailable', error.message);
      if (manual) window.showWarningMessage('Check Claude Code and move Sessions into Explorer manually if needed.');
    } finally {
      busy = false;
    }
  }
  context.subscriptions.push(
    commands.registerCommand('codedockLayout.open', () => open(true)),
    workspace.onDidGrantWorkspaceTrust(() => open()),
    extensions.onDidChange(() => open())
  );
  return open();
}
module.exports = { activate };
