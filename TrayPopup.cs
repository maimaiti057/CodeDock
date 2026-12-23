using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

partial class Switcher {
 TrayPopup popup;

 sealed class TrayPopup:Form {
   const int W=320;
   readonly Switcher app;
   readonly Panel list=new Panel{AutoScroll=true,TabStop=false};
   readonly ToolTip hints=new ToolTip{InitialDelay=350,ReshowDelay=80};
   readonly Font title=new Font("Microsoft YaHei UI",10,FontStyle.Bold);
   readonly Font small=new Font("Segoe UI",8.5f);
   readonly Font nameFont=new Font("Segoe UI Semibold",10);
   readonly Font normal=new Font("Microsoft YaHei UI",9.5f);
   readonly Button[] tabs=new Button[2];
   readonly Button wake,exit;
   bool saved;
   int footer;
   string current;
   string[] paths;
   public TrayPopup(Switcher owner){
     app=owner;
     AutoScaleMode=AutoScaleMode.None;FormBorderStyle=FormBorderStyle.None;
     ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;TopMost=true;
     DoubleBuffered=true;KeyPreview=true;BackColor=Ink(0x222329);
     Text="Code 侧栏 · 项目菜单";
     Add(this,"新建窗口",247,10,28,28,()=>Run(app.NewWindow),"plus");
     Add(this,"打开文件夹",279,10,28,28,()=>Run(app.Open),"folder");
     for(int i=0;i<2;i++){
       bool archive=i==1;
       tabs[i]=Add(this,archive?"已归档":"项目",17+i*143,49,143,26,()=>{saved=archive;Populate();},"tab");
     }
     Controls.Add(list);
     wake=Add(this,"显示侧栏",9,0,122,34,()=>Run(app.Wake),"wake");
     exit=Add(this,"全部退出",201,0,110,34,()=>{if(app.quitting!=null)Run(app.CancelExit);else Run(app.ExitAll);},"exit");

     Deactivate+=(s,e)=>Hide();
     KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape){Hide();e.Handled=true;}};
   }
   void Run(Action command){
     Hide();
     app.BeginInvoke(command);
   }
   protected override void Dispose(bool disposing){
     if(disposing){hints.Dispose();title.Dispose();small.Dispose();nameFont.Dispose();normal.Dispose();}
     base.Dispose(disposing);
   }
   static void TextAt(Graphics g,string text,Font font,int color,int x,int y,int w,int h,bool centered=false){
     var flags=TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding|TextFormatFlags.SingleLine;
     if(centered)flags|=TextFormatFlags.HorizontalCenter;
     TextRenderer.DrawText(g,text,font,new Rectangle(S(x),S(y),S(w),S(h)),Ink(color),flags);
   }
   sealed class Item:Button {
     public Action<Graphics,bool> Draw;
     protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);Invalidate();}
     protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);Invalidate();}
     protected override void OnPaint(PaintEventArgs e){
       var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
       g.ScaleTransform(scale,scale);
       Draw(g,ClientRectangle.Contains(PointToClient(Cursor.Position))||(Focused&&ShowFocusCues));
     }
   }
   Button Add(Control parent,string label,int x,int y,int width,int height,Action action,string kind,string path=null){
     var b=new Item{Text=label,AccessibleName=label,Cursor=Cursors.Hand,FlatStyle=FlatStyle.Flat,Margin=Padding.Empty,TabIndex=parent.Controls.Count};
     b.SetBounds(S(x),S(y),S(width),S(height));
     b.Click+=(s,e)=>action();
     if(kind=="folder"||kind=="plus"||path!=null)hints.SetToolTip(b,path??label);
     b.Draw=(g,hot)=>{
       int fg=hot?0xffffff:0xd2d3de;
       g.Clear(BackColor);
       if(kind=="tab"){
         bool selected=b==tabs[saved?1:0];
         g.Clear(Ink(0x34353e));
         if(selected||hot)Box(g,selected?0x515360:0x40424c,0,0,0,width,height,7);
         g.ResetTransform();
         TextAt(g,b.Text,normal,selected?0xffffff:0xb6b7c4,0,0,width,height,true);
         return;
       }
       if(hot)Box(g,kind=="exit"?0x492e37:0x32343e,0,0,0,width,height,8);
       if(kind=="plus"){
         Line(g,0xc3caff,1.6f,7,14,21,14);Line(g,0xc3caff,1.6f,14,7,14,21);return;
       }
       if(kind=="folder"){
         Line(g,fg,1.4f,6,20,6,8,11,8,13,10,22,10,22,20,6,20);
         Line(g,fg,1.4f,6,13,22,13);return;
       }
       if(kind=="project"){
         int tint=saved?0xabb2c8:Tile.colors[Math.Max(0,Array.IndexOf(app.scanned,path))%Tile.colors.Length];
         Box(g,0x383a46,0,7,8,32,32,9);
         Box(g,tint,0,15,17,8,6,2);Box(g,tint,0,15,19,16,12,2);
         Line(g,0x383a46,1.1f,16,21,30,21);
         if(Projects.Paths.Equals(current,path))Line(g,0xb3baff,1.9f,width-24,24,width-20,28,width-13,20);
         g.ResetTransform();
         TextAt(g,label,nameFont,0xedeef6,49,4,width-80,22);
         TextAt(g,path,small,0xaaaeba,49,25,width-73,18);return;
       }
       if(kind=="wake"){
         Box(g,hot?0x32343e:0x222329,fg,10,10,16,14,2);
         Line(g,fg,1.3f,15,11,15,23);
       }else{
         if(hot)fg=0xffadba;
         using(var p=new Pen(Ink(fg),1.5f))g.DrawArc(p,13,10,14,14,-55,290);
         Line(g,fg,1.5f,20,8,20,16);
       }
       g.ResetTransform();TextAt(g,b.Text,normal,fg,36,0,width-37,height);
     };
     parent.Controls.Add(b);return b;
   }
   void Populate(){
     list.SuspendLayout();list.AutoScrollPosition=Point.Empty;
     while(list.Controls.Count>0)list.Controls[0].Dispose();
     int y=0;
     var rows=paths.Where(p=>app.archived.Contains(p)==saved).ToArray();
     int width=298-(rows.Length*S(48)>list.Height?(int)Math.Ceiling(SystemInformation.VerticalScrollBarWidth/scale):0);
     foreach(var path in rows){
       string name=System.IO.Path.GetFileName(path);
       Add(list,name==""?path:name,0,y,width,48,()=>Run(()=>app.OpenProject(path)),"project",path);
       y+=48;
     }
     if(rows.Length==0)list.Controls.Add(new Label{Text=saved?"暂无归档项目":"暂无项目",TextAlign=ContentAlignment.MiddleCenter,Font=normal,ForeColor=Ink(0xaaaeba),Dock=DockStyle.Fill});
     list.ResumeLayout();foreach(var tab in tabs)tab.Invalidate();
   }
   public static Point Place(Rectangle area,Point click,Size size,bool overflow=false){
     int gap=S(8);
     int x=click.X-size.Width/2,y=click.Y-size.Height-(overflow?S(2.5f):gap);
     if(y<area.Top+gap&&click.Y+gap+size.Height<=area.Bottom-gap)y=click.Y+gap;
     return new Point(Math.Max(area.Left+gap,Math.Min(x,area.Right-gap-size.Width)),
                      Math.Max(area.Top+gap,Math.Min(y,area.Bottom-gap-size.Height)));
   }
   [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point point);
   [System.Runtime.InteropServices.DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr window,uint flags);
   [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
   static extern int GetClassName(IntPtr window,System.Text.StringBuilder name,int size);
   static Point TrayAnchor(Point click,Rectangle area,Size size,out bool overflow){
     overflow=false;
     // Capture the flyout before taking focus away from Explorer.
     var root=GetAncestor(WindowFromPoint(click),2);
     var name=new System.Text.StringBuilder(128);
     GetClassName(root,name,name.Capacity);
     Rect bounds;
     if((name.ToString()=="TopLevelWindowForOverflowXamlIsland"||name.ToString()=="NotifyIconOverflowWindow")
        &&GetWindowRect(root,out bounds)&&bounds.top-size.Height-S(16)>=area.Top)
     {
       overflow=true;
       // Win11 XAML overflow bounds include a transparent shadow above the visible panel.
       int inset=name.ToString()=="TopLevelWindowForOverflowXamlIsland"?S(13):0;
       return new Point(click.X,Math.Min(click.Y,bounds.top+inset));
     }
     return click;
   }
   public void Present(Point click){
     var area=Screen.FromPoint(click).WorkingArea;
     exit.Text=app.quitting==null?"全部退出":"停止等待";
     hints.SetToolTip(exit,app.quitting==null?"关闭所有 VS Code 窗口并退出侧栏":"保留侧栏，不再等待关闭");
     paths=app.projects;current=app.active==IntPtr.Zero?null:app.MatchProject(app.active);
     int n=paths.Count(app.archived.Contains);
     saved=paths.Length>0&&n==paths.Length;
     tabs[0].Text="项目   "+(paths.Length-n);tabs[1].Text="已归档   "+n;
     int max=Math.Max(1,Math.Min(7,((int)(area.Height/scale)-160)/48));
     int rows=Math.Max(1,Math.Min(max,Math.Max(n,paths.Length-n)));
     footer=92+48*rows;
     Size=new Size(S(W),S(footer+47));
     bool overflow;
     var anchor=TrayAnchor(click,area,Size,out overflow);
     Location=Place(area,anchor,Size,overflow);
     list.SetBounds(S(11),S(85),S(298),S(48*rows));
     wake.Top=exit.Top=S(footer+6);
     using(var path=new GraphicsPath()){
       int d=S(18);
       path.AddArc(0,0,d,d,180,90);path.AddArc(Width-d,0,d,d,270,90);
       path.AddArc(Width-d,Height-d,d,d,0,90);path.AddArc(0,Height-d,d,d,90,90);
       path.CloseFigure();Region=new Region(path);
     }
     Populate();Invalidate();Show();SetForegroundWindow(Handle);Activate();
   }
   protected override void OnPaint(PaintEventArgs e){
     var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(scale,scale);
     Box(g,0x222329,0x484a55,0.5f,0.5f,W-1,footer+46,9);
     Box(g,0x34353e,0,14,46,292,32,9);
     Line(g,0x3b3c46,1,1,footer,W-1,footer);
     g.ResetTransform();
     g.DrawIcon(app.Icon,new Rectangle(S(17),S(14),S(20),S(20)));
     TextAt(g,"Code 侧栏",title,0xf3f3fa,45,4,185,40);
   }
 }
}
