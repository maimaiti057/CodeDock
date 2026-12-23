using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Web.Script.Serialization;

static class Projects {
 internal static readonly StringComparer Paths=StringComparer.OrdinalIgnoreCase;
 internal static readonly string Store=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WinHelperCodeSidebar","archive.txt");
 internal static HashSet<string> Load(){
   return new HashSet<string>(File.Exists(Store)?File.ReadAllLines(Store):new string[0],Paths);
 }
 internal static void Save(HashSet<string> set){
   Directory.CreateDirectory(Path.GetDirectoryName(Store));
   string tmp=Store+".tmp";
   File.WriteAllLines(tmp,set);
   if(File.Exists(Store))File.Replace(tmp,Store,null);else File.Move(tmp,Store);
 }
 internal static string[] Read(){
   var root=Environment.GetEnvironmentVariable("CLAUDE_CONFIG_DIR");
   if(String.IsNullOrEmpty(root))root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".claude");
   var folder=Path.Combine(root,"projects");
   var found=new HashSet<string>(Paths);
   var json=new JavaScriptSerializer();
   if(!Directory.Exists(folder))return found.ToArray();
   foreach(var dir in new DirectoryInfo(folder).GetDirectories()){
     if((dir.Attributes&FileAttributes.ReparsePoint)!=0)continue;
     foreach(var file in dir.GetFiles("*.jsonl").OrderByDescending(f=>f.LastWriteTimeUtc)){
       try{
         using(var stream=file.Open(FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))
         using(var reader=new StreamReader(stream)){
           for(int i=0;i<100;i++){
             string line=reader.ReadLine();
             if(line==null)break;
             if(line.Length>2000000||!line.Contains("\"cwd\""))continue;
             object value;
             try{
               var row=json.DeserializeObject(line) as Dictionary<string,object>;
               if(row==null||!row.TryGetValue("cwd",out value))continue;
             }catch(ArgumentException){continue;}catch(InvalidOperationException){continue;}
             var path=value as string;
             if(path==null||!System.Text.RegularExpressions.Regex.IsMatch(path,@"^[a-zA-Z]:[\\/]"))continue;
             path=Path.GetFullPath(path);
             if(path.Length>3)path=path.TrimEnd('\\');
             if(Directory.Exists(path))found.Add(path);
             break;
           }
         }
       }catch(IOException){}catch(UnauthorizedAccessException){}catch(ArgumentException){}catch(NotSupportedException){}
     }
   }
   return found.OrderBy(p=>Path.GetFileName(p),Paths).ToArray();
 }
}
