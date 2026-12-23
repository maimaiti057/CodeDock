const assert = require('node:assert/strict');
const test = require('node:test');
const vm = require('node:vm');
const fs = require('node:fs');
const src = fs.readFileSync(require.resolve('../layout-extension/extension.js'), 'utf8');
async function setup(trusted, existing=false, enabled=true) {
  const calls = [], events = {}, state = new Map();
  const vscode = {
    workspace: {
      workspaceFolders: [{uri:{scheme:'file'}}], isTrusted: trusted,
      onDidGrantWorkspaceTrust: fn => events.trust=fn,
      getConfiguration: () => ({inspect: () => ({globalValue: enabled})})
    },
    extensions: {
      onDidChange: fn => events.changed=fn,
      getExtension: () => ({activate: async () => calls.push('activate')})
    },
    window: {tabGroups:{all:[{tabs:existing?[{input:{viewType:'mainThreadWebview-claudeVSCodePanel'}}]:[]}] }},
    commands: {registerCommand: (_,fn) => events.manual=fn,executeCommand: async id=>calls.push(id)}
  };
  const mod={};
  vm.runInNewContext(src,{module:mod,require:id=>{assert.equal(id,'vscode');return vscode;},console});
  const context={subscriptions:[],workspaceState:{get:key=>state.get(key),update:(key,value)=>state.set(key,value)}};
  await mod.exports.activate(context);
  return {calls,events,vscode};
}
test('wait for trust, ignore duplicate events, open once',async()=>{
  const {calls,events,vscode}=await setup(false);
  await events.changed();
  assert.deepEqual(calls,[]);
  vscode.workspace.isTrusted=true;
  await Promise.all([events.trust(),events.changed()]);
  await events.changed();
  assert.deepEqual(calls,['activate','claudeVSCodeSessionsList.focus','claude-vscode.editor.open']);
});
test('preserve restored Claude tabs without stealing focus',async()=>{
  const {calls}=await setup(true,true);
  assert.deepEqual(calls,['activate']);
});
test('manual retry after opt out; skip remote and empty windows',async()=>{
  const {calls,events,vscode}=await setup(true,false,false);
  assert.deepEqual(calls,[]);
  await events.manual();
  assert.equal(calls.length,3);
  vscode.workspace.workspaceFolders[0].uri.scheme='vscode-remote';
  vscode.window.showInformationMessage=()=>{};
  await events.manual();
  vscode.workspace.workspaceFolders=[];
  await events.manual();
  assert.equal(calls.length,3);
});
