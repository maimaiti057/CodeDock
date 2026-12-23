using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

partial class Switcher {
 static readonly string orderFile=Path.Combine(Path.GetDirectoryName(Projects.Store),"project-order.txt");
 static string[] LoadOrder(){
   try{return File.ReadAllLines(orderFile).Distinct(Projects.Paths).ToArray();}
   catch(IOException){return new string[0];}
   catch(UnauthorizedAccessException){return new string[0];}
 }
 string[] savedOrder=LoadOrder();
 string[] scanned=new string[0];
 // A newly opened folder is a project even before its first Claude session.
 readonly HashSet<string> localProjects=new HashSet<string>(Projects.Paths);
 void IncludeFolder(string path){
   if(!LocalFolder(path)||!localProjects.Add(path)||scanned.Contains(path,Projects.Paths))return;
   scanned=scanned.Concat(new[]{path}).ToArray();
   projects=SortedProjects();last=null;
 }
 long retryDiscovery;
 string unmatchedKey;
 void DiscoverFolders(Dictionary<IntPtr,string> titles){
   if(!scanComplete)return;
   var unknown=titles.Values.Where(t=>t!="Visual Studio Code"&&ProjectForTitle(t)==null).ToArray();
   if(unknown.Length==0){unmatchedKey=null;return;}
   string key=String.Join("|",unknown);
   if(key==unmatchedKey&&clock.ElapsedMilliseconds<retryDiscovery)return;
   unmatchedKey=key;retryDiscovery=clock.ElapsedMilliseconds+3000;
   var folders=CodeFolders().ToArray();
   foreach(var title in unknown){
     var path=UniqueProject(title,folders);
     if(path!=null)IncludeFolder(path);
   }
 }
 string[] SortedProjects(){
   var available=new HashSet<string>(scanned,Projects.Paths);
   return savedOrder.Where(available.Contains).Concat(scanned.Except(savedOrder,Projects.Paths)).ToArray();
 }
 // Reorder only the slots belonging to this group, leaving missing folders in place.
 static string[] MoveProject(string[] all,string[] group,string source,int slot){
   var items=group.ToList();
   int from=items.IndexOf(source);
   if(from<0||slot<0||slot>items.Count)return all;
   items.RemoveAt(from);
   items.Insert(slot>from?slot-1:slot,source);
   var members=new HashSet<string>(group,Projects.Paths);
   int i=0;
   return all.Select(p=>members.Contains(p)?items[i++]:p).ToArray();
 }
 Tile pressed;
 Point down;
 bool moving;
 int dropSlot;
 Tile[] groupRows;
 void EnableMove(Tile row,string path){
   row.Tag=path;
   row.MouseDown+=(s,e)=>{
     if(e.Button!=MouseButtons.Left)return;
     pressed=row;down=e.Location;
   };
   row.MouseMove+=(s,e)=>{
     if(pressed!=row||e.Button!=MouseButtons.Left)return;
     if(!moving){
       if(Math.Abs(e.Y-down.Y)<SystemInformation.DragSize.Height)return;
       moving=true;row.SuppressClick=true;row.Controls[0].Visible=false;
       groupRows=panel.Controls.OfType<Tile>().Where(t=>t.Tag is string&&t.Archived==row.Archived).OrderBy(t=>t.Top).ToArray();
       tips.Hide(row);
     }
     MarkSlot(new Point(row.Left+e.X,row.Top+e.Y));
   };
   row.MouseUp+=(s,e)=>{
     if(pressed!=row||e.Button!=MouseButtons.Left)return;
     if(moving)MarkSlot(new Point(row.Left+e.X,row.Top+e.Y));
     FinishMove(true);
   };
 }
 void MarkSlot(Point p){
   bool inside=p.X>=0&&p.X<panel.ClientSize.Width&&p.Y>=Math.Max(0,groupRows.First().Top-S(9))&&p.Y<=Math.Min(panel.ClientSize.Height,groupRows.Last().Bottom+S(9));
   dropSlot=inside?groupRows.Count(t=>p.Y>=t.Top+t.Height/2):-1;
   pressed.Cursor=inside?Cursors.SizeNS:Cursors.No;
   for(int i=0;i<groupRows.Length;i++){
     var row=groupRows[i];
     int mark=dropSlot==i?-1:(dropSlot==groupRows.Length&&i==dropSlot-1?1:0);
     if(mark!=row.Mark){row.Mark=mark;row.Invalidate();}
   }
 }
 void FinishMove(bool commit){
   var source=pressed;pressed=null;
   if(!moving)return;
   moving=false;
   source.Cursor=Cursors.Hand;
   foreach(var row in groupRows){row.Mark=0;row.Invalidate();}
   // Button.Click may arrive before MouseUp. Keep the click guard until the message ends.
   BeginInvoke((Action)(()=>{if(!source.IsDisposed)source.SuppressClick=false;}));
   if(!commit||dropSlot<0)return;
   var group=groupRows.Select(t=>(string)t.Tag).ToArray();
   var all=savedOrder.Concat(projects.Except(savedOrder,Projects.Paths)).ToArray();
   if(group.Except(all,Projects.Paths).Any())return; // A scan removed a folder during the drag.
   var next=MoveProject(all,group,(string)source.Tag,dropSlot);
   if(next.SequenceEqual(all,Projects.Paths))return;
   try{
     Directory.CreateDirectory(Path.GetDirectoryName(orderFile));
     string tmp=orderFile+".tmp";
     File.WriteAllLines(tmp,next);
     if(File.Exists(orderFile))File.Replace(tmp,orderFile,null);else File.Move(tmp,orderFile);
     savedOrder=next;projects=SortedProjects();last=null;
   }catch(Exception error){MessageBox.Show("无法保存项目顺序："+error.Message);}
 }
 void DragTick(){
   if(pressed==null)return;
   if(!pressed.Capture||!Visible||IsIconic(Handle)){FinishMove(false);return;}
   if(!moving||!panel.VerticalScroll.Visible)return;
   Point p=panel.PointToClient(Cursor.Position);
   if(!panel.ClientRectangle.Contains(p))return;
   int dy=p.Y<S(18)?-S(15):p.Y>panel.ClientSize.Height-S(18)?S(15):0;
   if(dy!=0){panel.AutoScrollPosition=new Point(0,Math.Max(0,-panel.AutoScrollPosition.Y+dy));MarkSlot(p);}
 }
 protected override bool ProcessCmdKey(ref Message msg,Keys key){
   if(key==Keys.Escape&&moving){pressed.Capture=false;FinishMove(false);return true;}
   return base.ProcessCmdKey(ref msg,key);
 }
}
