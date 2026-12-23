using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;

partial class Switcher {
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 static float scale;
 static int S(float v){return (int)Math.Round(v*scale);}
 static Color Ink(int rgb){return Color.FromArgb(unchecked((int)0xff000000)|rgb);}
 static void Box(Graphics g,int fill,int border,float x,float y,float w,float h,float r){
   using(var path=new GraphicsPath()){
     float d=r*2;
     path.AddArc(x,y,d,d,180,90);path.AddArc(x+w-d,y,d,d,270,90);
     path.AddArc(x+w-d,y+h-d,d,d,0,90);path.AddArc(x,y+h-d,d,d,90,90);path.CloseFigure();
     using(var brush=new SolidBrush(Ink(fill)))g.FillPath(brush,path);
     if(border!=0)using(var pen=new Pen(Ink(border),1/scale))g.DrawPath(pen,path);
   }
 }
 static void Line(Graphics g,int color,float thickness,params float[] coords){
   using(var p=new Pen(Ink(color),thickness)){
     p.StartCap=p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;
     var points=new PointF[coords.Length/2];
     for(int i=0;i<points.Length;i++)points[i]=new PointF(coords[i*2],coords[i*2+1]);
     g.DrawLines(p,points);
   }
 }
 static void Caption(Graphics g,string text,Font font,int color,int x,int w,int h){
   TextRenderer.DrawText(g,text,font,new Rectangle(x,0,w,h),Ink(color),TextFormatFlags.NoPadding|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
 }
 class Tile:Button {
   public bool Selected,Archived,Open;
   public int Index,Count,Mark;
   public bool SuppressClick;
   protected override void OnClick(EventArgs e){if(!SuppressClick)base.OnClick(e);}
   public string Kind="project";
   public Tile(){SetStyle(ControlStyles.OptimizedDoubleBuffer|ControlStyles.UserPaint,true);}
   protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);Invalidate();}
   protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);Invalidate();}
   internal static readonly int[] colors={0x86baff,0xf3b878,0x70d7c1,0xc6a0fe,0xf194ac,0x99ce7c};
   protected override void OnPaint(PaintEventArgs e){
     var g=e.Graphics;g.Clear(BackColor);g.SmoothingMode=SmoothingMode.AntiAlias;
     bool hot=ClientRectangle.Contains(PointToClient(Cursor.Position))||(Focused&&ShowFocusCues);
     float w=Width/scale,h=Height/scale;
     g.ScaleTransform(scale,scale);
     if(Kind=="tool"){
       bool plus=AccessibleName=="新窗口";
       if(hot||plus)Box(g,hot?0x3c4153:0x30354c,0,1,1,w-2,h-2,7);
       int ink=plus?0xc3caff:0xb1b6c6;
       if(plus){
         Line(g,ink,1.5f,7,13,19,13);Line(g,ink,1.5f,13,7,13,19);
       }else{
         Line(g,ink,1.3f,6,18,6,7,11,7,13,9,20,9,20,18,6,18);
         Line(g,ink,1.3f,6,12,20,12);

       }
       return;
     }
     if(Kind=="archive"){
       int c=hot?0xe2e6f5:0x999fb1;
       if(Open)Line(g,c,1.4f,9,14,13,18,17,14);else Line(g,c,1.4f,11,12,15,16,11,20);
       Box(g,0x292c37,0,w-28,7,21,18,8);
       g.ResetTransform();Caption(g,"已归档",Font,c,S(26),Width-S(62),Height);
       TextRenderer.DrawText(g,Count.ToString(),Font,new Rectangle(Width-S(28),0,S(21),Height),Ink(c),TextFormatFlags.NoPadding|TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
       return;
     }
     int fill=Selected?(hot?0x393e64:0x303558):(hot?0x2d313f:0x21242e);
     Box(g,fill,Selected?0x8089df:(hot?0x51576a:0x313541),1,1,w-2,h-2,9);
     if(Mark!=0){
       float y=Mark<0?1.5f:h-1.5f;
       Line(g,0xbac6ff,2.5f,6,y,w-6,y);
     }
     int tint=Archived?0x969cad:colors[Index%colors.Length];
     float cy=h/2;
     // Two layers form the tab and front of each folder.
     Box(g,tint,0,10,cy-6,7,6,1.6f);
     Box(g,tint,0,10,cy-4,15,10,2);
     Line(g,fill,1,11,cy-2,24,cy-2);
     if(Selected&&!hot)Box(g,0xb6bfff,0,w-12,cy-2,4,4,2);
     g.ResetTransform();
     Caption(g,Text,Font,Selected?0xffffff:Archived?0xb4b8c5:0xe1e4ed,S(32),Width-S(hot&&Controls.Count>0?58:Selected?48:39),Height);
   }
 }
 class ArchiveAction:Button {
   public bool Saved;
   protected override void OnPaint(PaintEventArgs e){
     var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(scale,scale);
     bool hot=ClientRectangle.Contains(PointToClient(Cursor.Position));
     g.Clear(Ink(Parent is Tile&&((Tile)Parent).Selected?0x393e64:0x2d313f));if(hot)Box(g,0x464d65,0,0,0,21,21,6);
     int c=hot?0xffffff:0xc2c8dd;
     if(Saved){Line(g,c,1.4f,8,5,4,9,8,13);Line(g,c,1.4f,4,9,13,9,16,12,16,16);}
     else {Line(g,c,1.2f,5,9,5,16,16,16,16,9);Line(g,c,1.2f,4,6,17,6,17,9,4,9,4,6);Line(g,c,1.2f,9,12,12,12);}
   }
 }
 readonly Panel bar=new Panel();
 int ListWidth {get{return S(ColumnWidth)-S(14);}}
 int ListHeight {get{return Math.Max(S(48),area.Height-S(58));}}
 void CenterGroup(){
   int available=ListHeight;
   int rowsHeight=panel.Controls.Count==0?0:panel.Controls[panel.Controls.Count-1].Bottom+panel.VerticalScroll.Value;
   int height=Math.Min(available,rowsHeight+S(3));
   int top=Math.Max(S(6),(area.Height-height-S(42))/2);
   bar.SetBounds(S(7),top,ListWidth,S(34));
   panel.SetBounds(S(7),top+S(42),ListWidth,height);
 }
 void SetupBar(){
   Controls.Add(bar);
   bar.Paint+=(s,e)=>{
     var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(scale,scale);
     Line(g,0x8a94ef,1.7f,5,17,13,21,21,17);
     Line(g,0x8a94ef,1.7f,5,21,13,25,21,21);
     using(var b=new SolidBrush(Ink(0xb9c1ff)))g.FillPolygon(b,new[]{new Point(4,13),new Point(13,8),new Point(22,13),new Point(13,18)});
     g.ResetTransform();Caption(g,"项目",bar.Font,0xf0f2fa,S(29),S(48),bar.Height);
   };
   bar.Font=new Font("Microsoft YaHei UI",10,FontStyle.Bold);
 }
}
