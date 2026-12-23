using System;
using System.IO;
using Microsoft.Win32;

partial class Switcher {
 // VS Code creates an empty profile if the requested name is unknown.
 // Only request the named profile after an explicit opt-in at startup.
 static bool useDockProfile;
 static string WindowArguments(string folder){
   var args=useDockProfile?"--new-window --profile CodeDock":"--new-window";
   return folder==null?args:args+" --folder-uri \""+new Uri(folder).AbsoluteUri+"\"";
 }
 static string CodeExecutable(){
   var configured=Environment.GetEnvironmentVariable("CODEDOCK_CODE_EXE");
   if(!String.IsNullOrWhiteSpace(configured)){
     if(Path.IsPathRooted(configured)&&File.Exists(configured)&&
        String.Equals(Path.GetFileName(configured),"Code.exe",StringComparison.OrdinalIgnoreCase))
       return Path.GetFullPath(configured);
     throw new FileNotFoundException("Check CODEDOCK_CODE_EXE. Expected the full path to Code.exe.");
   }
   foreach(var root in new[]{Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs"),
       Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)}){
     if(String.IsNullOrEmpty(root))continue;
     var exe=Path.Combine(root,"Microsoft VS Code","Code.exe");
     if(File.Exists(exe))return exe;
   }
   foreach(var hive in new[]{Registry.CurrentUser,Registry.LocalMachine}){
     using(var key=hive.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\App Paths\Code.exe")){
       var exe=key==null?null:key.GetValue(null) as string;
       if(!String.IsNullOrEmpty(exe)&&Path.IsPathRooted(exe)&&File.Exists(exe))return exe;
     }
   }
   throw new FileNotFoundException("Install VS Code Stable or set CODEDOCK_CODE_EXE to the full path to Code.exe.");
 }
}
