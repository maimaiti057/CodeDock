using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

partial class Switcher {
 [StructLayout(LayoutKind.Sequential)]
 struct Rect { public int left,top,right,bottom; }
 [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
 [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h,int mode);
 [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out Rect r);
 [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int width,int height,uint flags);
 [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
 [StructLayout(LayoutKind.Sequential)]
 struct MonitorInfo { public int size; public Rect screen,work; public int flags; }
 [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr h,int flags);
 [DllImport("user32.dll")] static extern bool GetMonitorInfo(IntPtr monitor,ref MonitorInfo info);
 [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h,int key,out Rect r,int size);
 [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h,int key,ref int value,int size);

 readonly HashSet<IntPtr> changed=new HashSet<IntPtr>();
 bool minimized;
 IntPtr previousFocus;
 void Quiet(IntPtr h){
   int one=1;
   if(!changed.Contains(h)&&DwmSetWindowAttribute(h,3,ref one,4)==0)changed.Add(h);
 }
 void ResetEffects(){
   int zero=0;
   foreach(var h in Windows().Where(changed.Contains))DwmSetWindowAttribute(h,3,ref zero,4);
 }
 void Column(Rectangle work){
   area=work;
   Bounds=new Rectangle(work.Left,work.Top,S(ColumnWidth),work.Height);
   CenterGroup();
 }
 void Fit(IntPtr h){
   if(IsIconic(h)||IsZoomed(h))ShowWindow(h,9);
   var sidebar=Handle;
   var old=SetThreadDpiAwarenessContext(new IntPtr(-4));
   try{
     Rect outer,frame,column;
     var info=new MonitorInfo{size=Marshal.SizeOf(typeof(MonitorInfo))};
     if(!GetWindowRect(h,out outer)||!GetWindowRect(sidebar,out column)||
        !GetMonitorInfo(MonitorFromWindow(sidebar,2),ref info))return;
     int x=column.right,y=info.work.top,r=info.work.right,b=info.work.bottom;
     // DWM reports physical pixels without invisible resize borders.
     if(DwmGetWindowAttribute(h,9,out frame,16)==0&&Math.Abs(frame.left-outer.left)<64&&Math.Abs(frame.top-outer.top)<64){
       x+=outer.left-frame.left;y+=outer.top-frame.top;
       r+=outer.right-frame.right;b+=outer.bottom-frame.bottom;
     }
     if(x!=outer.left||y!=outer.top||r!=outer.right||b!=outer.bottom)
       SetWindowPos(h,IntPtr.Zero,x,y,r-x,b-y,0x14);
   }finally{SetThreadDpiAwarenessContext(old);}
 }
 void SelectWindow(IntPtr h){
   var wins=Windows();if(!wins.Contains(h))return;
   active=h;minimized=false;
   if(!Visible)Show();
   Remember(MatchProject(h)??CodeFolder(Title(h)));
   if(IsIconic(Handle))ShowWindow(Handle,9);
   Quiet(h);
   if(IsIconic(h))ShowWindow(h,9);
   var dialog=PendingDialog(h);
   if(IsWindowEnabled(h))Fit(h);
   foreach(var other in wins.Where(v=>v!=h&&!IsIconic(v))){Quiet(other);ShowWindow(other,7);}
   if(dialog!=IntPtr.Zero){
     if(IsIconic(dialog))ShowWindowAsync(dialog,9);
     SetForegroundWindow(dialog);
   }else SetForegroundWindow(h);
   SetWindowPos(Handle,h,0,0,0,0,0x13);
   previousFocus=IntPtr.Zero;
 }
 void Follow(List<IntPtr> wins){
   var fg=GetForegroundWindow();
   var owner=GetAncestor(fg,GA_ROOTOWNER);
   if(owner!=fg&&wins.Contains(owner)&&!IsWindowEnabled(owner))fg=owner;
   bool codeFocus=wins.Contains(fg)&&!IsIconic(fg);
   changed.RemoveWhere(h=>h!=Handle&&!wins.Contains(h));
   if(!Visible){
     // A tray-only sidebar is not a minimized window. Do not wake a parked editor.
     var opened=codeFocus?fg:wins.FirstOrDefault(h=>!IsIconic(h));
     if(opened!=IntPtr.Zero)SelectWindow(opened);
     return;
   }
   bool closed=active!=IntPtr.Zero&&!wins.Contains(active);
   if(!wins.Contains(active))active=wins.FirstOrDefault(h=>!IsIconic(h));
   if(active==IntPtr.Zero)active=wins.FirstOrDefault();
   if(codeFocus)active=fg;
   if(closed&&!codeFocus){
     minimized=false;active=IntPtr.Zero;
     foreach(var h in wins.Where(w=>!IsIconic(w)))ShowWindow(h,7);
     Hide();
     previousFocus=fg;return;
   }
   if(active==IntPtr.Zero){minimized=IsIconic(Handle);previousFocus=fg;return;}
   foreach(var h in wins)Quiet(h);
   if(minimized){
     if(codeFocus||!IsIconic(Handle)||!IsIconic(active)){SelectWindow(active);return;}
     return;
   }

   if(IsIconic(Handle)||IsIconic(active)){
     minimized=true;
     foreach(var h in wins.Where(w=>!IsIconic(w)))ShowWindow(h,7);
     if(!IsIconic(Handle))ShowWindow(Handle,7);
     return;
   }

   foreach(var h in wins.Where(w=>w!=active&&!IsIconic(w)))ShowWindow(h,7);
   // Let the modal dialog own focus and z-order until the user dismisses it.
   if(!IsWindowEnabled(active)){previousFocus=IntPtr.Zero;return;}
   var work=Screen.FromHandle(active).WorkingArea;
   if(area!=work)Column(work);
   Fit(active);
   if(fg!=previousFocus){
     if(codeFocus)SetWindowPos(Handle,active,0,0,0,0,0x13);
     else if(fg==Handle)SetWindowPos(active,Handle,0,0,0,0,0x13);
   }
   previousFocus=fg;
 }
}
