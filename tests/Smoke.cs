using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

partial class Switcher {
 class ExplorerView {public string id{get;set;} public bool isHidden{get;set;} public int order{get;set;}}
 class ExtensionEntry {public Dictionary<string,string> identifier{get;set;}}
 static void Check(bool ok){if(!ok)throw new Exception("CodeDock smoke check failed");}
 public static void Smoke(){
   string dir=Path.Combine(Path.GetTempPath(),"CodeDock test "+Guid.NewGuid());
   Directory.CreateDirectory(dir);
   var exe=Path.Combine(dir,"Code.exe");
   File.WriteAllText(exe,"");
   Environment.SetEnvironmentVariable("CODEDOCK_CODE_EXE",exe);
   Check(CodeExecutable()==exe);
   Check(WindowArguments(null)=="--new-window");
   Check(!WindowArguments(dir).Contains("--profile"));
   useDockProfile=true;
   Check(WindowArguments(null)=="--new-window --profile CodeDock");
   Check(WindowArguments(dir)=="--new-window --profile CodeDock --folder-uri \""+new Uri(dir).AbsoluteUri+"\"");
   useDockProfile=false;
   var json=new System.Web.Script.Serialization.JavaScriptSerializer();
   var template=json.Deserialize<Dictionary<string,string>>(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"CodeDock.code-profile")));
   Check(template["name"]=="CodeDock"&&template.Count==4);
   var settings=json.Deserialize<Dictionary<string,string>>(template["settings"]);
   var options=json.Deserialize<Dictionary<string,string>>(settings["settings"]);
   Check(options.Count==4&&options["claudeCode.preferredLocation"]=="panel");
   Check(options["workbench.secondarySideBar.defaultVisibility"]=="hidden");
   var state=json.Deserialize<Dictionary<string,Dictionary<string,string>>>(template["globalState"])["storage"];
   Check(state.Count==2&&state["views.customizations"].Contains("\"claudeVSCodeSessionsList\":\"workbench.view.explorer\""));
   var views=json.Deserialize<ExplorerView[]>(state["workbench.explorer.views.state.hidden"]);
   var sessions=views.Single(v=>v.id=="claudeVSCodeSessionsList");
   Check(!sessions.isHidden&&sessions.order<views.Single(v=>v.id=="workbench.explorer.fileView").order);
   var extensions=json.Deserialize<ExtensionEntry[]>(template["extensions"]);
   Check(extensions.Single().identifier["id"]=="anthropic.claude-code");
   Environment.SetEnvironmentVariable("CLAUDE_CONFIG_DIR",dir);
   Check(Projects.Read().Length==0);
   File.Delete(exe);
   Directory.Delete(dir);
   Console.WriteLine("CodeDock smoke checks passed.");
 }
}
class SmokeTest {static void Main(){Switcher.Smoke();}}
