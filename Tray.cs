using System;
using System.Drawing;

using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;

partial class Switcher {
 readonly NotifyIcon tray=new NotifyIcon();

 [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]
 static extern uint PrivateExtractIcons(string file,int index,int width,int height,out IntPtr handle,IntPtr ids,uint count,uint flags);
 [DllImport("user32.dll")] static extern int GetSystemMetrics(int index);
 [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h,int msg,IntPtr wp,IntPtr lp);
 static Icon AppIcon(int size){
   try{
     string exe=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)+@"\Programs\Microsoft VS Code\Code.exe";
     IntPtr raw;
     if(System.IO.File.Exists(exe)&&PrivateExtractIcons(exe,0,size,size,out raw,IntPtr.Zero,1,0)==1&&raw!=IntPtr.Zero){
       try{return (Icon)Icon.FromHandle(raw).Clone();}finally{DestroyIcon(raw);}
     }
   }catch(Exception){ /* An unavailable editor icon must not block startup. */ }
   return (Icon)SystemIcons.Application.Clone();
 }
 void UpdateProjectLabel(string current,string windowTitle){
   string name=current==null?null:System.IO.Path.GetFileName(current);
   if(name==null&&windowTitle!=null){
     if(windowTitle=="Visual Studio Code")return;
     var suffix=windowTitle.LastIndexOf(" - Visual Studio Code",StringComparison.OrdinalIgnoreCase);
     if(suffix>0){
       string caption=windowTitle.Substring(0,suffix);
       int split=caption.LastIndexOf(" - ",StringComparison.Ordinal);
       name=split<0?caption:caption.Substring(split+3);
     }
   }
   if(String.IsNullOrEmpty(name))name="Code 侧栏";
   if(Text!=name)Text=name;
   string label=name=="Code 侧栏"?name:"Code 侧栏 · "+name;
   if(label.Length>62)label=label.Substring(0,61)+"…";
   if(tray.Text!=label)tray.Text=label;
 }
 void SetupTray(){
   Icon=AppIcon(GetSystemMetrics(11));
   tray.Icon=AppIcon(GetSystemMetrics(49));
   Shown+=(s,e)=>{
     SendMessage(Handle,0x80,(IntPtr)1,Icon.Handle);
     SendMessage(Handle,0x80,IntPtr.Zero,tray.Icon.Handle);
   };
   tray.Text="Code 侧栏";
   popup=new TrayPopup(this);
   tray.MouseUp+=(s,e)=>{
     if(e.Button!=MouseButtons.Right)return;

     popup.Present(Cursor.Position);
   };
   tray.MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left){popup.Hide();Wake();}};
   tray.Visible=true;
   FormClosed+=(s,e)=>{
     timer.Stop();tray.Visible=false;
     var icon=tray.Icon;tray.Dispose();popup.Dispose();icon.Dispose();Icon.Dispose();
   };
 }
 [DllImport("user32.dll", SetLastError=true)]
 static extern bool PostMessage(IntPtr window,uint message,IntPtr wParam,IntPtr lParam);
 [DllImport("user32.dll")] static extern bool IsWindowEnabled(IntPtr window);
 System.Collections.Generic.HashSet<IntPtr> quitting;
 readonly System.Diagnostics.Stopwatch exitWait=new System.Diagnostics.Stopwatch();
 void ExitAll(){
   if(quitting!=null)return;
   var targets=Windows();
   if(targets.Count==0){Close();return;}
   quitting=new System.Collections.Generic.HashSet<IntPtr>(targets);
   // Allow native confirmation dialogs and taskbar switching during shutdown.
   Restore();
   tray.Text="等待 VS Code 关闭";
   foreach(var h in targets){
     if(Windows().Contains(h))PostMessage(h,0x0010,IntPtr.Zero,IntPtr.Zero);
   }
   exitWait.Restart();
 }
 void CancelExit(){
   quitting=null;exitWait.Reset();last="";
 }
 bool WaitingForExit(System.Collections.Generic.List<IntPtr> wins){
   if(quitting==null)return false;
   if(wins.Count==0){timer.Stop();BeginInvoke((Action)Close);return true;}
   if(wins.Any(h=>!quitting.Contains(h))){CancelExit();return false;}
   if(wins.Any(h=>!IsWindowEnabled(h)))exitWait.Restart();
   if(exitWait.ElapsedMilliseconds<5000)return true;
   // A veto or unresponsive editor must not leave a deferred exit armed.
   CancelExit();
   tray.ShowBalloonTip(3000,"已保留侧栏","仍有 VS Code 窗口未关闭，请检查保存提示。",ToolTipIcon.Info);
   return false;
 }
 void Wake(){
   if(quitting!=null)CancelExit();
   if(!Visible){
     if(LocalFolder(recent)){resumeRequested=true;ResumeProject();return;}
     Show();
   }
   if(active!=IntPtr.Zero&&Windows().Contains(active)){SelectWindow(active);return;}
   minimized=false;ShowWindow(Handle,9);Activate();SetForegroundWindow(Handle);
 }
 void OpenProject(string path){
   var h=Windows().FirstOrDefault(w=>Projects.Paths.Equals(MatchProject(w),path));
   if(h==IntPtr.Zero)Launch(path);else SelectWindow(h);
 }
 void NewWindow(){
   try{System.Diagnostics.Process.Start(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)+@"\Programs\Microsoft VS Code\Code.exe","--new-window");}
   catch(Exception e){MessageBox.Show(e.Message);}
 }
}
