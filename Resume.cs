using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Threading;

partial class Switcher {
 static readonly string recentFile=Path.Combine(Path.GetDirectoryName(Projects.Store),"last-project.txt");
 static EventWaitHandle shortcut;
 [DllImport("user32.dll")] static extern bool AllowSetForegroundWindow(int processId);
 bool resumeRequested=true;
 string recent,observedTitle;
 IntPtr observedHandle;
 long launchingUntil;
 static bool LocalFolder(string path){
   return !String.IsNullOrEmpty(path)&&path.Length>=3&&Char.IsLetter(path[0])&&path[1]==':'&&path[2]=='\\'&&Directory.Exists(path);
 }
 static string ReadRecent(){
   try{
     var path=File.ReadAllText(recentFile);
     if(LocalFolder(path))return path;
   }catch(IOException){}catch(UnauthorizedAccessException){}
   return null;
 }
 // Only consult VS Code's local folder metadata to resolve a non-CC window title.
 static string CodeFolder(string title){return UniqueProject(title,CodeFolders());}
 static IEnumerable<string> CodeFolders(){
   try{
     string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"Code","User","globalStorage","storage.json");
     var data=new JavaScriptSerializer{MaxJsonLength=8388608}.Deserialize<CodeState>(File.ReadAllText(file));
     if(data==null)return new string[0];
     var folders=new HashSet<string>(Projects.Paths);
     Action<string> add=raw=>{
       if(String.IsNullOrEmpty(raw)||!raw.StartsWith("file:///",StringComparison.OrdinalIgnoreCase))return;
       var path=Uri.UnescapeDataString(raw.Substring(8)).Replace('/','\\');
       if(LocalFolder(path))folders.Add(path);
     };
     if(data.windowsState!=null&&data.windowsState.lastActiveWindow!=null)add(data.windowsState.lastActiveWindow.folder);

     if(data.backupWorkspaces!=null&&data.backupWorkspaces.folders!=null)
       foreach(var item in data.backupWorkspaces.folders)if(item!=null)add(item.folderUri);
     return folders;
   }catch(Exception){return new string[0];}
 }
 class CodeState {public WindowStateData windowsState{get;set;} public BackupData backupWorkspaces{get;set;}}
 class WindowStateData {public FolderData lastActiveWindow{get;set;}}
 class BackupData {public FolderData[] folders{get;set;}}
 class FolderData {public string folder{get;set;} public string folderUri{get;set;}}
 void Remember(string path){
   if(Projects.Paths.Equals(path,recent)||!LocalFolder(path))return;
   try{
     Directory.CreateDirectory(Path.GetDirectoryName(recentFile));
     var tmp=recentFile+".tmp";
     File.WriteAllText(tmp,path);
     if(File.Exists(recentFile))File.Replace(tmp,recentFile,null);else File.Move(tmp,recentFile);
     recent=path;
   }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void TrackProject(string current,Dictionary<IntPtr,string> titles){
   if(!scanComplete||resumeRequested||active==IntPtr.Zero||IsIconic(active)||minimized)return;
   string title;
   if(!titles.TryGetValue(active,out title)||title=="Visual Studio Code")return;
   if(observedHandle==active&&observedTitle==title)return;
   observedHandle=active;observedTitle=title;
   var path=current??CodeFolder(title);
   if(path!=null){launchingUntil=0;Remember(path);}
 }
 void ResumeProject(){
   if(!scanComplete||!resumeRequested||quitting!=null)return;
   resumeRequested=false;
   if(clock.ElapsedMilliseconds<launchingUntil)return;
   if(!LocalFolder(recent))recent=ReadRecent();
   if(recent==null){Wake();return;}
   if(archived.Contains(recent)){archiveOpen=true;last="";}
   var h=Windows().FirstOrDefault(w=>Projects.Paths.Equals(MatchProject(w),recent)||
     (MatchProject(w)==null&&UniqueProject(Title(w),new[]{recent})!=null));
   if(h!=IntPtr.Zero){SelectWindow(h);return;}
   launchingUntil=clock.ElapsedMilliseconds+5000;
   Launch(recent);
 }
}
