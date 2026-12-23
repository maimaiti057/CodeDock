using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

partial class Switcher : Form {
 delegate bool Visit(IntPtr h,IntPtr data);
 [DllImport("user32.dll")] static extern bool EnumWindows(Visit v,IntPtr data);
 [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32.dll")] static extern bool ShowWindowAsync(IntPtr h,int mode);
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out int id);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr h,StringBuilder b,int n);
 static string Title(IntPtr h){
   var b=new StringBuilder(1024); GetWindowText(h,b,1024);return b.ToString();
 }
 const int GW_OWNER=4, GW_ENABLEDPOPUP=6, GA_ROOTOWNER=3;
 [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h,int command);
 [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr h,int flags);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,StringBuilder name,int size);
 static bool EditorWindow(IntPtr h){
   // Native dialogs can have exactly the same caption as a new editor.
   if(!IsWindowVisible(h)||GetWindow(h,GW_OWNER)!=IntPtr.Zero)return false;
   var name=new StringBuilder(64);
   GetClassName(h,name,name.Capacity);
   return name.ToString()=="Chrome_WidgetWin_1"&&Title(h).Contains("Visual Studio Code");
 }
 static IntPtr PendingDialog(IntPtr editor){
   if(IsWindowEnabled(editor))return IntPtr.Zero;
   var dialog=GetWindow(editor,GW_ENABLEDPOPUP);
   return dialog!=IntPtr.Zero&&dialog!=editor&&IsWindowVisible(dialog)&&
     GetAncestor(dialog,GA_ROOTOWNER)==editor?dialog:IntPtr.Zero;
 }
 static List<IntPtr> Windows(){
   var ids=new HashSet<int>(Process.GetProcessesByName("Code").Select(p=>{using(p)return p.Id;}));
   var list=new List<IntPtr>();
   EnumWindows((h,d)=>{
     int id;GetWindowThreadProcessId(h,out id);
     if(ids.Contains(id)&&EditorWindow(h))list.Add(h);
     return true;
   },IntPtr.Zero);return list;
 }
 readonly Timer timer=new Timer{Interval=100};
 readonly Panel panel=new Panel{AutoScroll=true};
 readonly ToolTip tips=new ToolTip();
 readonly Color dark=Ink(0x161820);
 List<IntPtr> order=new List<IntPtr>();
 IntPtr active;
 string last="";

 int ticks=0;
 Rectangle area=Screen.PrimaryScreen.WorkingArea;
 Tile Btn(string s,int x,int y,int width,Action click){
   var b=new Tile{Text=s,Left=x,Top=y,Width=width,Height=S(43),FlatStyle=FlatStyle.Flat,BackColor=dark,ForeColor=Color.FromArgb(219,222,229),Cursor=Cursors.Hand};
   b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=Color.FromArgb(49,53,61);
   b.Click+=(o,e)=>click();Controls.Add(b);return b;
 }
 void Open(){
   using(var dlg=new FolderBrowserDialog()){
    dlg.Description="选择要在新 VS Code 窗口中打开的项目";
    timer.Stop();
    try{if(dlg.ShowDialog(this)==DialogResult.OK)
     Launch(dlg.SelectedPath);}
    catch(Exception e){MessageBox.Show(e.Message);}
    finally{timer.Start();}
   }
 }
 Switcher(){
   Text="Code 侧栏";FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=true;
   StartPosition=FormStartPosition.Manual;BackColor=dark;
   AutoScaleMode=AutoScaleMode.None;Font=new Font("Segoe UI",9);DoubleBuffered=true;


   SetupBar();
   Tool("\uE710","新窗口",118,NewWindow);
   Tool("\uE8B7","打开项目",149,Open);
   SetupTray();

   Controls.Add(panel);
   ClientSizeChanged+=(s,e)=>last=null;
   Column(area);Shown+=(s,e)=>{Quiet(Handle);RefreshList();Scan();};
   timer.Tick+=(o,e)=>{
    if(shortcut!=null&&shortcut.WaitOne(0))resumeRequested=true;
    DragTick();ResumeProject();RefreshList();if(++ticks%300==0)Scan();
   };timer.Start();
 }
 readonly HashSet<string> archived=Projects.Load();
 string[] projects=new string[0];
 bool archiveOpen,scanning,scanComplete;
 void Scan(){
   if(scanning)return;
   scanning=true;
   var worker=new System.ComponentModel.BackgroundWorker();
   worker.DoWork+=(sender,e)=>e.Result=Projects.Read();
   worker.RunWorkerCompleted+=(sender,e)=>{
    scanning=false;scanComplete=true;worker.Dispose();
    if(!IsDisposed&&e.Error==null){
      scanned=((string[])e.Result).Concat(localProjects.Concat(savedOrder).Concat(archived).Where(LocalFolder)).Distinct(Projects.Paths).ToArray();
      var result=SortedProjects();
      if(!projects.SequenceEqual(result,Projects.Paths)){projects=result;last="";RefreshList();}
    }
   };
   worker.RunWorkerAsync();
 }
 const int ColumnWidth=184;
 int rowWidth;
 readonly Font icons=new Font("Segoe MDL2 Assets",10);
 readonly ToolTip commands=new ToolTip{InitialDelay=250,ReshowDelay=80};
 void Tool(string glyph,string label,int x,Action click){
   var b=Btn(glyph,S(x-8),S(4),S(26),click);b.Height=S(26);b.Kind="tool";bar.Controls.Add(b);
   b.Font=icons;b.AccessibleName=label;commands.SetToolTip(b,label);
 }
 void Launch(string path){
   try{
     if(!System.IO.Directory.Exists(path)){MessageBox.Show("目录已不存在："+path);Scan();return;}
     var exe=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"Programs\Microsoft VS Code\Code.exe");
     Process.Start(exe,"--new-window --folder-uri \""+new Uri(path).AbsoluteUri+"\"");
     IncludeFolder(path);Remember(path);

   }catch(Exception ex){MessageBox.Show(ex.Message);}
 }
 string MatchProject(IntPtr window){
   return ProjectForTitle(Title(window));
 }
 string ProjectForTitle(string title){return UniqueProject(title,projects);}
 static string UniqueProject(string title,IEnumerable<string> candidates){
   var suffix=" - Visual Studio Code";
   int end=title.LastIndexOf(suffix,StringComparison.OrdinalIgnoreCase);
   if(end<0)return null;
   var caption=title.Substring(0,end);
   var matches=candidates.Where(p=>{
     var name=System.IO.Path.GetFileName(p);
     return name.Length>0&&(Projects.Paths.Equals(name,caption)||caption.EndsWith(" - "+name,StringComparison.OrdinalIgnoreCase));
   }).ToArray();
   return matches.Length==1?matches[0]:null;
 }
 void ProjectRow(string path,string current,ref int y){
   bool saved=archived.Contains(path);
   string name=System.IO.Path.GetFileName(path);
   if(name==""||projects.Count(p=>Projects.Paths.Equals(System.IO.Path.GetFileName(p),name))>1)name=path;
   var b=Btn(name,0,y,rowWidth,()=>OpenProject(path));
   b.Selected=Projects.Paths.Equals(current,path);b.Index=Array.IndexOf(scanned,path);b.Archived=saved; panel.Controls.Add(b);tips.SetToolTip(b,path);
   var action=new ArchiveAction{Saved=saved,Width=S(22),Height=S(22),Left=rowWidth-S(26),Top=S(11),Visible=false,Cursor=Cursors.Hand,FlatStyle=FlatStyle.Flat};
   action.Click+=(sender,e)=>{     if(saved)archived.Remove(path);else archived.Add(path);
     try{Projects.Save(archived);}
     catch(Exception ex){if(saved)archived.Add(path);else archived.Remove(path);MessageBox.Show(ex.Message);return;}
     last="";RefreshList();
   };
   action.AccessibleName=saved?"还原":"归档";tips.SetToolTip(action,action.AccessibleName);
   b.Controls.Add(action);
   EnableMove(b,path);
   b.MouseEnter+=(s,e)=>{action.Visible=!moving;b.Invalidate();};
   EventHandler leave=(s,e)=>{if(!b.ClientRectangle.Contains(b.PointToClient(Cursor.Position))){action.Visible=false;b.Invalidate();}};
   b.MouseLeave+=leave;action.MouseLeave+=leave;
   y+=S(51);
 }
 // A Code HWND is usable before Electron has set its workspace title.
 // Keep docking immediate, but only create standalone cards for settled titles.
 readonly Stopwatch clock=Stopwatch.StartNew();
 readonly Dictionary<IntPtr,long> unmatchedSince=new Dictionary<IntPtr,long>();
 Dictionary<IntPtr,string> StandaloneTitles(Dictionary<IntPtr,string> titles,long now){
   var visible=new Dictionary<IntPtr,string>();
   foreach(var h in unmatchedSince.Keys.Where(h=>!titles.ContainsKey(h)).ToArray())unmatchedSince.Remove(h);
   foreach(var entry in titles){
     var h=entry.Key;
     if(ProjectForTitle(entry.Value)!=null){unmatchedSince.Remove(h);continue;}
     if(!unmatchedSince.ContainsKey(h))unmatchedSince[h]=now;
     long age=now-unmatchedSince[h];
     bool placeholder=entry.Value.Trim()=="Visual Studio Code";
     if(!scanComplete||age<(placeholder?6000:350))continue;
     visible[h]=entry.Value;
   }
   return visible;
 }
 void RefreshList(){
   var wins=Windows();
   if(WaitingForExit(wins))return;
   order=order.Where(wins.Contains).Concat(wins.Except(order)).ToList();
   Follow(wins);SyncTabs(wins);
   var titles=order.ToDictionary(h=>h,Title);
   DiscoverFolders(titles);
   var standalone=StandaloneTitles(titles,clock.ElapsedMilliseconds);
   var current=titles.ContainsKey(active)?ProjectForTitle(titles[active]):null;
   TrackProject(current,titles);
   UpdateProjectLabel(current,titles.ContainsKey(active)?titles[active]:null);
   // Do not cache a layout built from a minimized Windows client rectangle.
   if(!Visible||IsIconic(Handle)||WindowState==FormWindowState.Minimized){last=null;return;}
   string key=area.Height+"|"+current+"|"+String.Join("|",order.Where(standalone.ContainsKey).Select(h=>(h==active?"*":"")+h+standalone[h]));
   if(pressed!=null||last==key)return;last=key;

   int scroll=-panel.AutoScrollPosition.Y; panel.AutoScrollPosition=Point.Empty;panel.SuspendLayout();tips.RemoveAll();
   while(panel.Controls.Count>0)panel.Controls[0].Dispose();
   int y=0; int rows=standalone.Count+projects.Count(p=>archiveOpen||!archived.Contains(p)); rowWidth=ListWidth-(rows*S(51)+S(41)>ListHeight?SystemInformation.VerticalScrollBarWidth:0);
   foreach(var h in order.Where(standalone.ContainsKey)){
     var title=standalone[h];
     var parts=title.Split(new[]{" - "},StringSplitOptions.None);
     string name=parts[Math.Max(0,parts.Length-2)]; if(parts.Length>2)name+="  ·  "+parts[0];
     if(standalone.Values.Count(t=>t==title)>1)name+="  #"+(1+order.TakeWhile(other=>other!=h).Count(other=>standalone.ContainsKey(other)&&standalone[other]==title)); var b=Btn(name,0,y,rowWidth,()=>{
      if(!Windows().Contains(h))return;
      SelectWindow(h);
     });
     b.Selected=h==active;
     panel.Controls.Add(b);tips.SetToolTip(b,title);y+=S(51);
   }
   var live=projects.Where(p=>!archived.Contains(p)).ToArray();

   foreach(var path in live)ProjectRow(path,current,ref y);
   var saved=projects.Where(archived.Contains).ToArray();
   y+=S(2);var toggle=Btn((archiveOpen?"▾  ":"▸  ")+"已归档   "+saved.Length,0,y,rowWidth,()=>{archiveOpen=!archiveOpen;last="";RefreshList();});
   toggle.Kind="archive";toggle.Count=saved.Length;toggle.Open=archiveOpen;toggle.Height=S(32);toggle.Font=Font;
   panel.Controls.Add(toggle);y+=S(39);
   if(archiveOpen)foreach(var path in saved)ProjectRow(path,current,ref y);
   CenterGroup();panel.ResumeLayout();panel.AutoScrollPosition=new Point(0,scroll);
 }
 [ComImport,Guid("56FDF342-FD6D-11d0-958A-006097C9A090"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Tabs {void HrInit();void AddTab(IntPtr h);void DeleteTab(IntPtr h);}
 Tabs tabs;
 HashSet<IntPtr> hidden=new HashSet<IntPtr>();
 void Restore(){
   foreach(var h in hidden.ToArray())try{if(tabs!=null&&Windows().Contains(h))tabs.AddTab(h);hidden.Remove(h);}catch(COMException){}
 }
 void SyncTabs(List<IntPtr> wins){
   if(tabs==null)return;
   hidden.RemoveWhere(h=>!wins.Contains(h));
   try{

    foreach(var h in wins)if(!hidden.Contains(h)){tabs.DeleteTab(h);hidden.Add(h);}
   }catch(COMException){Restore();tabs=null;}
 }
 [STAThread] static void Main(string[] args){
   bool first;
   using(shortcut=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,"Local\\WinHelperCodeSidebarResume"))
   using(var mutex=new System.Threading.Mutex(true,"Local\\WinHelperCodeSidebar",out first)){
    if(!first){
      foreach(var p in Process.GetProcessesByName("CodeSidebar"))using(p){
        if(p.Id!=Process.GetCurrentProcess().Id)AllowSetForegroundWindow(p.Id);
      }
      shortcut.Set();return;
    }
    SetProcessDPIAware();using(var g=Graphics.FromHwnd(IntPtr.Zero))scale=g.DpiX/96f; Application.EnableVisualStyles();
    var f=new Switcher();
    try{
     if(!args.Contains("--no-hide")){
      f.tabs=(Tabs)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("56FDF344-FD6D-11d0-958A-006097C9A090")));
      f.tabs.HrInit();
     }
     Application.Run(f);
    }finally{f.ResetEffects();f.Restore();}
   }
 }
}
