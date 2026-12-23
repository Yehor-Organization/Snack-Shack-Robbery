param([string]$Out)
$ErrorActionPreference='Stop'
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System; using System.Drawing; using System.Drawing.Drawing2D; using System.Drawing.Imaging;
public static class Art {
  static string dir;
  static Color C(string h,int a=255){ var c=ColorTranslator.FromHtml("#"+h); return Color.FromArgb(a,c); }
  static SolidBrush B(string h,int a=255){ return new SolidBrush(C(h,a)); }
  static GraphicsPath RR(float x,float y,float w,float h,float r){ var p=new GraphicsPath(); float d=r*2; p.AddArc(x,y,d,d,180,90); p.AddArc(x+w-d,y,d,d,270,90); p.AddArc(x+w-d,y+h-d,d,d,0,90); p.AddArc(x,y+h-d,d,d,90,90); p.CloseFigure(); return p; }
  static void Save(string n,int w,int h,Action<Graphics> f){ using(var b=new Bitmap(w,h,PixelFormat.Format32bppArgb)){ using(var g=Graphics.FromImage(b)){ g.SmoothingMode=SmoothingMode.AntiAlias; g.PixelOffsetMode=PixelOffsetMode.HighQuality; g.Clear(Color.FromArgb(0,255,255,255)); f(g);} b.Save(System.IO.Path.Combine(dir,n+".png"),ImageFormat.Png);} }
  static PointF P(double x,double y){ return new PointF((float)x,(float)y); }
  static PointF[] Star(float cx,float cy,float R,float r,int n){ var a=new PointF[n*2]; for(int i=0;i<n*2;i++){ double t=-Math.PI/2+i*Math.PI/n; float q=i%2==0?R:r; a[i]=P(cx+Math.Cos(t)*q,cy+Math.Sin(t)*q);} return a; }
  static Pen Pn(Brush b,float w){ return new Pen(b,w){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round}; }
  public static void Run(string o){ dir=o; var W=Brushes.White;
    Save("panel",96,96,g=>{ g.FillPath(B("2A1C14"),RR(1,1,94,94,11)); g.FillPath(W,RR(5,5,86,86,7)); });
    Save("outline",96,96,g=>g.DrawPath(new Pen(W,2.5f),RR(11,11,74,74,3)));
    Save("button",96,112,g=>{ g.FillPath(B("2A1C14"),RR(1,1,94,110,12)); g.FillPath(W,RR(5,5,86,94,8)); });
    Save("burst",128,128,g=>g.FillPolygon(W,Star(64,64,63,51,16)));
    Save("shadow",128,128,g=>g.FillPath(B("2A1C14",130),RR(33,35,78,78,9)));
    Save("glow",256,256,g=>{ var p=new GraphicsPath(); p.AddEllipse(0,0,256,256); var b=new PathGradientBrush(p){CenterColor=Color.White,SurroundColors=new[]{Color.FromArgb(0,255,255,255)}}; g.FillPath(b,p); });
    Save("vignette",512,288,g=>{ var p=new GraphicsPath(); p.AddEllipse(-160,-90,832,468); g.FillRectangle(new SolidBrush(Color.FromArgb(255,255,255,255)),0,0,0,0); var b=new PathGradientBrush(p){CenterColor=Color.FromArgb(0,255,255,255),SurroundColors=new[]{Color.White}}; b.FocusScales=new PointF(0.45f,0.45f); g.FillRectangle(b,0,0,512,288); });
    Save("circle",128,128,g=>g.FillEllipse(W,2,2,124,124));
    Save("rays",1024,1024,g=>{ for(int i=0;i<16;i++){ double a=i*Math.PI/8,b2=a+Math.PI/16; g.FillPolygon(W,new[]{P(512,512),P(512+900*Math.Cos(a),512+900*Math.Sin(a)),P(512+900*Math.Cos(b2),512+900*Math.Sin(b2))}); } });
    Save("coin",128,128,g=>{ g.FillEllipse(B("C97A00"),6,10,116,116); g.FillEllipse(B("F2B32B"),6,3,116,116); g.FillEllipse(B("FFD873"),18,15,92,92); g.FillEllipse(B("F2B32B"),23,20,82,82); var f=new Font("Arial",58,FontStyle.Bold,GraphicsUnit.Pixel); var s=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}; g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAlias; g.DrawString("$",f,B("A85F00"),new RectangleF(0,2,128,122),s); });
    Save("clock",128,128,g=>{ g.FillRectangle(W,54,2,20,16); g.FillEllipse(W,10,16,108,108); g.CompositingMode=CompositingMode.SourceCopy; g.FillEllipse(new SolidBrush(Color.FromArgb(0,255,255,255)),24,30,80,80); g.CompositingMode=CompositingMode.SourceOver; var p=Pn(W,11); g.DrawLine(p,64,70,64,46); g.DrawLine(p,64,70,80,80); });
    Save("lock",128,128,g=>{ g.DrawArc(new Pen(W,14),36,12,56,64,180,180); g.DrawLine(new Pen(W,14),36,42,36,64); g.DrawLine(new Pen(W,14),92,42,92,64); g.FillPath(W,RR(20,56,88,64,14)); g.CompositingMode=CompositingMode.SourceCopy; var t=new SolidBrush(Color.FromArgb(0,255,255,255)); g.FillEllipse(t,54,72,20,20); g.FillRectangle(t,60,84,8,20); });
    Save("check",128,128,g=>g.DrawLines(Pn(W,20),new[]{P(24,68),P(52,96),P(104,34)}));
    Save("star",128,128,g=>{ var s=Star(64,68,56,25,5); g.FillPolygon(W,s); g.DrawPolygon(Pn(W,8),s); });
    Save("shield",128,128,g=>{ var p=new GraphicsPath(); p.AddLines(new[]{P(64,6),P(112,24)}); p.AddBezier(112,24,116,80,92,108,64,122); p.AddBezier(64,122,36,108,12,80,16,24); p.CloseFigure(); g.FillPath(W,p); g.CompositingMode=CompositingMode.SourceCopy; g.FillPolygon(new SolidBrush(Color.FromArgb(0,255,255,255)),Star(64,60,28,12,5)); });
    Save("eye",128,128,g=>{ var p=new GraphicsPath(); p.AddBezier(4,64,34,14,94,14,124,64); p.AddBezier(124,64,94,114,34,114,4,64); g.FillPath(W,p); g.CompositingMode=CompositingMode.SourceCopy; g.FillEllipse(new SolidBrush(Color.FromArgb(0,255,255,255)),38,38,52,52); g.CompositingMode=CompositingMode.SourceOver; g.FillEllipse(W,50,50,28,28); });
    Save("pause",128,128,g=>{ g.FillPath(W,RR(28,22,26,84,8)); g.FillPath(W,RR(74,22,26,84,8)); });
    Save("crouch",128,128,g=>{ g.FillEllipse(W,64,14,34,34); var p=Pn(W,20); g.DrawLines(p,new[]{P(70,58),P(38,74),P(70,90),P(44,112)}); g.DrawLines(Pn(W,14),new[]{P(70,60),P(92,80),P(108,72)}); g.DrawLine(Pn(W,14),44,114,66,114); });
    Save("bag",128,128,g=>{ g.DrawArc(new Pen(B("8A4B1F"),10),42,6,44,48,180,180); g.FillPath(B("B5652B"),RR(18,30,92,90,22)); g.FillPath(B("D98242"),RR(18,30,92,48,20)); g.FillPath(B("8A4B1F"),RR(34,74,60,36,10)); g.FillRectangle(B("F2B32B"),56,66,16,20); });
    Save("awning",256,64,g=>{ for(int i=0;i<4;i++){ var b=i%2==0?B("E23B2E"):B("FFF3D6"); g.FillRectangle(B("2A1C14"),i*64,0,64,34); g.FillEllipse(B("2A1C14"),i*64,4,64,59); g.FillRectangle(b,i*64+3,5,58,29); g.FillEllipse(b,i*64+3,6,58,51); } g.FillRectangle(B("000000",40),0,0,256,10); });
    Save("menu",1920,1080,Menu); Save("mugshot",1920,1080,Mug); }
  static void Building(Graphics g,Random r,float x,float w,float top,string c){ g.FillRectangle(B(c),x,top,w,860-top); for(float yy=top+24;yy<800;yy+=44) for(float xx=x+18;xx<x+w-26;xx+=38) if(r.Next(100)<32) g.FillRectangle(B("FFD36B",r.Next(60,170)),xx,yy,16,22); }
  static void Thief(Graphics g,float x,float y,float s,bool flip){ var st=g.Save(); g.TranslateTransform(x,y); g.ScaleTransform(flip?-s:s,s);
    g.FillEllipse(B("000000",80),-90,150,190,22);
    g.DrawLines(Pn(B("2A1C14"),34),new[]{P(-6,60),P(-44,104),P(-70,154)}); g.DrawLines(Pn(B("40291B"),34),new[]{P(10,60),P(40,102),P(30,154)});
    g.DrawLine(Pn(B("E23B2E"),18),-72,158,-48,158); g.DrawLine(Pn(B("E23B2E"),18),28,158,54,158);
    g.FillEllipse(B("B5652B"),-128,-76,110,120); g.FillEllipse(B("D98242"),-118,-72,84,84); g.FillRectangle(B("E23B2E"),-98,-98,22,46); g.FillRectangle(B("F2B32B"),-74,-92,18,36); g.FillRectangle(B("5FA84F"),-122,-86,20,34);
    var body=RR(-38,-52,84,128,34); g.FillPath(B("FFF3D6"),body); g.SetClip(body); for(int i=0;i<6;i++) g.FillRectangle(B("2A1C14"),-60,-46+i*24,140,12); g.ResetClip();
    g.DrawLines(Pn(B("2A1C14"),24),new[]{P(22,-26),P(-8,6),P(-52,-26)}); g.DrawLines(Pn(B("FFF3D6"),22),new[]{P(30,-26),P(70,2),P(96,-28)}); g.FillEllipse(B("F2B98A"),84,-46,28,28);
    g.FillEllipse(B("F2B98A"),-26,-134,84,84); g.FillPie(B("2A1C14"),-32,-146,96,92,180,180); g.FillPath(B("2A1C14"),RR(-34,-106,100,12,6)); g.FillPath(B("2A1C14"),RR(-26,-98,86,22,10)); g.FillEllipse(Brushes.White,14,-96,16,16); g.FillEllipse(Brushes.White,38,-96,16,16); g.FillEllipse(B("2A1C14"),21,-92,8,8); g.FillEllipse(B("2A1C14"),45,-92,8,8); g.DrawArc(Pn(B("8A3B2A"),4),16,-80,26,18,20,130); g.Restore(st); }
  static void Menu(Graphics g){ g.FillRectangle(new LinearGradientBrush(new Rectangle(0,0,1920,900),C("F9CB55"),C("E2582B"),90f),0,0,1920,900); var r=new Random(7);
    for(int yy=0;yy<34;yy++) for(int xx=0;xx<82;xx++){ float q=13f*(1f-yy/34f); g.FillEllipse(B("FFF3D6",70),xx*24+(yy%2)*12-q/2,yy*20-q/2,q,q); }
    for(int i=6;i>0;i--) g.FillEllipse(B("FFF0BE",12),1560-i*26,70-i*26,170+i*52,170+i*52); g.FillEllipse(B("FFF0BE"),1560,70,170,170); g.FillEllipse(B("FBE09A"),1600,110,34,34); g.FillEllipse(B("FBE09A"),1660,160,46,46); g.FillEllipse(B("FBE09A"),1650,92,20,20);
    float x=-20; while(x<1940){ float w=r.Next(110,200); Building(g,r,x,w,r.Next(300,520),"CE5A2E"); x+=w; } x=-60; while(x<1940){ float w=r.Next(130,240); Building(g,r,x,w,r.Next(470,640),"9E3B24"); x+=w+r.Next(0,30); }
    g.FillRectangle(B("3A241A"),0,850,1920,230); g.FillRectangle(B("6B432C"),0,850,1920,26); for(int i=0;i<12;i++) g.FillRectangle(B("F2B32B",120),i*180+20,980,90,10);
    g.FillRectangle(B("2C7A78"),460,430,1000,424); g.FillRectangle(B("1F5F5E"),460,430,1000,18); g.FillRectangle(B("FFF0BE"),500,590,560,220); g.FillRectangle(B("FFD36B"),500,740,560,70); for(int k=0;k<2;k++){ g.FillRectangle(B("8A4B1F"),500,668+k*72,560,8); for(int i=0;i<17;i++){ string[] cs={"E23B2E","5FA84F","F2B32B","2C7A8C","FFFFFF"}; int h=r.Next(26,50); g.FillRectangle(B(cs[r.Next(5)]),512+i*32,668+k*72-h,22,h);} } g.DrawRectangle(new Pen(B("FFF3D6"),12),500,590,560,220);
    g.FillRectangle(B("FFF3D6"),1130,570,240,284); g.FillRectangle(B("FFF0BE"),1146,586,98,268); g.FillRectangle(B("FFF0BE"),1256,586,98,268); g.FillRectangle(B("E23B2E"),1226,700,8,60); g.FillRectangle(B("E23B2E"),1266,700,8,60);
    for(int i=0;i<18;i++){ var b=i%2==0?B("E23B2E"):B("FFF3D6"); g.FillPolygon(b,new[]{P(470+i*54.5,490),P(470+(i+1)*54.5,490),P(440+(i+1)*57.8,560),P(440+i*57.8,560)}); g.FillEllipse(b,440+i*57.8f,532,57.8f,54); }
    g.FillPolygon(B("FFF0BE",34),new[]{P(500,810),P(1060,810),P(1180,1000),P(380,1000)}); g.FillPolygon(B("FFF0BE",44),new[]{P(1146,854),P(1354,854),P(1440,1010),P(1080,1010)});
    Thief(g,1660,838,1.15f,false); g.FillRectangle(B("2A1C14"),236,560,12,300); g.FillEllipse(B("FFF0BE"),214,520,56,56); for(int i=5;i>0;i--) g.FillEllipse(B("FFF0BE",14),242-i*36,548-i*36,i*72,i*72);
    g.FillRectangle(new LinearGradientBrush(new Rectangle(0,560,1920,521),C("2A1C14",0),C("2A1C14",235),90f),0,561,1920,519); }
  static void Mug(Graphics g){ g.FillRectangle(new LinearGradientBrush(new Rectangle(0,0,1920,1080),C("DCC79E"),C("8F6F4A"),90f),0,0,1920,1080); for(int i=0;i<9;i++){ g.FillRectangle(B("4A3322",i%2==0?150:70),0,110+i*110,1920,i%2==0?7:4); } g.FillRectangle(B("2E2018"),0,940,1920,140);
    for(int i=6;i>0;i--) g.FillEllipse(B("FFFFFF",14),960-i*110,480-i*90,i*220,i*180); Thief(g,960,700,2.0f,false);
    for(int i=0;i<=12;i++){ float x=i*158-12; g.FillRectangle(B("2A1C14"),x,0,34,1080); g.FillRectangle(B("7A5C3E"),x+6,0,8,1080); } g.FillRectangle(B("2A1C14"),0,60,1920,30); g.FillRectangle(B("2A1C14"),0,990,1920,30); }
}
'@
New-Item -ItemType Directory -Force $Out | Out-Null
[Art]::Run($Out)
Get-ChildItem $Out -Filter *.png | Select-Object Name,Length
