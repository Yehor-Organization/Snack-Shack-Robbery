# Draws the app icon in every shape the platforms need: square, rounded, circle, Android layers and web favicon.
param([string]$Out)
$ErrorActionPreference='Stop'
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System; using System.IO; using System.Collections.Generic; using System.Drawing; using System.Drawing.Drawing2D; using System.Drawing.Imaging;
public static class Icon {
  static Color C(string h){ return ColorTranslator.FromHtml("#"+h); }
  static SolidBrush B(string h){ return new SolidBrush(C(h)); }
  static GraphicsPath Poly(params float[] v){ var p=new GraphicsPath(); var a=new PointF[v.Length/2]; for(int i=0;i<a.Length;i++) a[i]=new PointF(v[2*i],v[2*i+1]); p.AddPolygon(a); return p; }
  static GraphicsPath Turn(GraphicsPath p,float d,float x,float y){ var m=new Matrix(); m.RotateAt(d,new PointF(x,y)); p.Transform(m); return p; }
  static Pen Line(string c,float w){ return new Pen(C(c),w){LineJoin=LineJoin.Round,StartCap=LineCap.Round,EndCap=LineCap.Round}; }
  static Bitmap New(Action<Graphics> f){ var b=new Bitmap(1024,1024,PixelFormat.Format32bppArgb); using(var g=Graphics.FromImage(b)){ g.SmoothingMode=SmoothingMode.AntiAlias; g.PixelOffsetMode=PixelOffsetMode.HighQuality; f(g);} return b; }
  static void Back(Graphics g){ g.FillRectangle(B("F2B32B"),0,0,1024,1024); for(int i=0;i<12;i++){ double a=i*Math.PI/6+.13,b=a+Math.PI/12; g.FillPolygon(B("FBD277"),new[]{new PointF(512,560),new PointF((float)(512+1500*Math.Cos(a)),(float)(560+1500*Math.Sin(a))),new PointF((float)(512+1500*Math.Cos(b)),(float)(560+1500*Math.Sin(b)))}); } }
  static void Thief(Graphics g){
    string ink="2A1C14",skin="F0B787",shade="DB9560",cream="FFF3D6",red="E23B2E",choc="7A4526";
    float cx=752,cy=600; 
    var body=Poly(286,1200,300,812,392,722,632,722,724,812,738,1200);
    var head=Poly(368,430,656,430,668,566,628,668,566,722,458,722,396,668,356,566);
    var earL=Poly(362,520,326,512,318,560,338,612,372,606); var earR=Poly(662,520,698,512,706,560,686,612,652,606);
    var hat=Poly(346,452,350,356,400,268,474,222,556,226,628,274,674,360,678,452); var brim=Poly(328,434,696,428,702,500,324,506);
    var mask=Poly(350,518,674,514,670,604,604,624,548,596,476,596,420,626,354,606);
    var bar=Turn(Poly(698,430,806,430,806,570,698,570),13,cx,cy); var wrap=Turn(Poly(690,548,716,562,740,546,766,562,790,546,814,558,814,724,690,724),13,cx,cy);
    var sleeve=Poly(676,1200,664,800,712,742,800,762,838,820,850,1200); var hand=Turn(Poly(676,664,812,660,828,700,818,764,690,768,666,712),8,cx,cy);
    var all=new[]{body,earL,earR,head,hat,brim,bar,wrap,sleeve,hand};
    foreach(var p in all) g.DrawPath(Line(cream,74),p); foreach(var p in all) g.DrawPath(Line(ink,38),p);
    Striped(g,body,-3); g.FillPath(B(shade),earL); g.DrawPath(Line(ink,14),earL); g.FillPath(B(shade),earR); g.DrawPath(Line(ink,14),earR);
    g.FillPath(B(skin),head); var st=g.Save(); g.SetClip(head); g.FillPath(B(shade),Poly(590,430,680,430,680,730,540,730,612,660)); g.Restore(st); g.DrawPath(Line(ink,14),head);
    g.FillPath(B("3D2A20"),hat); st=g.Save(); g.SetClip(hat); g.FillPath(B("55392A"),Poly(350,440,356,360,406,274,480,226,520,224,452,300,420,440)); g.Restore(st); g.DrawPath(Line(ink,14),hat);
    g.FillPath(B(red),brim); st=g.Save(); g.SetClip(brim); for(int i=0;i<9;i++) g.DrawLine(Line("B3281F",8),352+i*42,420,350+i*42,520); g.Restore(st); g.DrawPath(Line(ink,14),brim);
    g.FillPath(B(ink),mask);
    g.FillPath(Brushes.White,Poly(398,560,430,534,476,540,490,570,456,590,412,586)); g.FillPath(Brushes.White,Poly(538,570,552,538,600,532,632,558,618,584,570,590));
    g.FillPath(B(ink),Poly(448,542,474,544,482,568,468,586,446,582,440,560)); g.FillPath(B(ink),Poly(596,538,620,544,628,562,616,582,594,584,586,562)); g.FillRectangle(Brushes.White,464,550,10,10); g.FillRectangle(Brushes.White,610,548,10,10);
    g.FillPath(B(shade),Poly(498,604,530,604,546,648,484,648)); g.DrawLines(Line(ink,13),new[]{new PointF(452,676),new PointF(500,692),new PointF(556,684),new PointF(588,656)});
    g.FillPath(B(choc),bar); st=g.Save(); g.SetClip(bar); var m=new Matrix(); m.RotateAt(13,new PointF(cx,cy)); g.MultiplyTransform(m); g.FillRectangle(B("96592F"),708,440,38,52); g.FillRectangle(B("96592F"),760,440,38,52); g.FillRectangle(B("96592F"),708,506,38,60); g.FillRectangle(B("96592F"),760,506,38,60); g.Restore(st); g.DrawPath(Line(ink,14),bar);
    g.FillPath(B(red),wrap); st=g.Save(); g.SetClip(wrap); g.MultiplyTransform(m); g.FillRectangle(B(cream),680,596,150,44); g.Restore(st); g.DrawPath(Line(ink,14),wrap);
    Striped(g,sleeve,2); g.FillPath(B(skin),hand); foreach(int y in new[]{690,716,742}) g.DrawLine(Line(ink,9),692,y-2,754,y); g.DrawPath(Line(ink,14),hand); }
  static void Striped(Graphics g,GraphicsPath p,float t){ g.FillPath(B("FFF3D6"),p); var s=g.Save(); g.SetClip(p); for(int i=0;i<9;i++) g.FillRectangle(B("2A1C14"),200,762+i*62+t*4,700,30); g.Restore(s); g.DrawPath(Line("2A1C14",14),p); }
  static void Scaled(Graphics g,float k,float dy){ var s=g.Save(); g.TranslateTransform(512,512+dy); g.ScaleTransform(k,k); g.TranslateTransform(-545,-512); Thief(g); g.Restore(s); }
  static Bitmap Cut(Bitmap src,GraphicsPath shape){ return New(g=>{ using(var t=new TextureBrush(src)) g.FillPath(t,shape); g.DrawPath(new Pen(C("2A1C14"),26){Alignment=PenAlignment.Inset},shape); }); }
  public static void Run(string o){
    var full=New(g=>{ Back(g); Scaled(g,1.32f,24); }); full.Save(Path.Combine(o,"icon.png"));
    var flat=full.Clone(new Rectangle(0,0,1024,1024),PixelFormat.Format24bppRgb); flat.Save(Path.Combine(o,"icon.png"));
    var rr=new GraphicsPath(); float d=400; rr.AddArc(14,14,d,d,180,90); rr.AddArc(1010-d,14,d,d,270,90); rr.AddArc(1010-d,1010-d,d,d,0,90); rr.AddArc(14,1010-d,d,d,90,90); rr.CloseFigure();
    var rounded=Cut(full,rr); rounded.Save(Path.Combine(o,"icon_rounded.png"));
    var small=New(g=>{ Back(g); Scaled(g,1.12f,18); }); var c=new GraphicsPath(); c.AddEllipse(14,14,996,996); Cut(small,c).Save(Path.Combine(o,"icon_round.png"));
    New(Back).Save(Path.Combine(o,"icon_android_back.png")); New(g=>Scaled(g,.92f,12)).Save(Path.Combine(o,"icon_android_front.png"));
    // An .ico holding PNGs at the sizes browsers use
    var pngs=new List<byte[]>(); int[] sizes={16,32,48,64}; foreach(int n in sizes) using(var b=new Bitmap(n,n,PixelFormat.Format32bppArgb)) using(var g=Graphics.FromImage(b)) using(var ms=new MemoryStream()){ g.InterpolationMode=InterpolationMode.HighQualityBicubic; g.PixelOffsetMode=PixelOffsetMode.HighQuality; g.DrawImage(rounded,new Rectangle(0,0,n,n)); b.Save(ms,ImageFormat.Png); pngs.Add(ms.ToArray()); }
    using(var w=new BinaryWriter(File.Create(Path.Combine(o,"favicon.ico")))){ w.Write((short)0); w.Write((short)1); w.Write((short)sizes.Length); int at=6+16*sizes.Length; for(int i=0;i<sizes.Length;i++){ w.Write((byte)sizes[i]); w.Write((byte)sizes[i]); w.Write((short)0); w.Write((short)1); w.Write((short)32); w.Write(pngs[i].Length); w.Write(at); at+=pngs[i].Length; } foreach(var p in pngs) w.Write(p); }
    // Contact sheet for checking
    New(g=>{ g.InterpolationMode=InterpolationMode.HighQualityBicubic; g.Clear(Color.Gray); g.DrawImage(flat,0,0,512,512); g.DrawImage(rounded,512,0,512,512); g.DrawImage(Image.FromFile(Path.Combine(o,"icon_round.png")),0,512,512,512); var s=g.Save(); var m=new GraphicsPath(); m.AddEllipse(512+85,512+85,341,341); g.SetClip(m); g.DrawImage(Image.FromFile(Path.Combine(o,"icon_android_back.png")),512,512,512,512); g.DrawImage(Image.FromFile(Path.Combine(o,"icon_android_front.png")),512,512,512,512); g.Restore(s); g.DrawImage(rounded,520,960,48,48); g.DrawImage(rounded,580,976,32,32); }).Save(Path.Combine(Path.GetTempPath(),"ssr_icon_sheet.png"));
  }
}
'@
New-Item -ItemType Directory -Force $Out | Out-Null
[Icon]::Run($Out)
