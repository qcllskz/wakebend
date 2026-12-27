using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
namespace Wakebend
{
    partial class Frame
    {
        void Stroke(int rgb,int alpha,double width,double x,double y,double x2,double y2)
        {
            using(var pen=new Pen(Ink(rgb,alpha),(float)width))
                g.DrawLine(pen,(float)x,(float)y,(float)x2,(float)y2);
        }
        void Poly(int rgb,int alpha,params PointF[] path)
        {
            using(var b=new SolidBrush(Ink(rgb,alpha)))g.FillPolygon(b,path);
        }
        void Disk(int rgb,int alpha,double x,double y,double r)
        {
            using(var b=new SolidBrush(Ink(rgb,alpha)))
                g.FillEllipse(b,(float)(x-r),(float)(y-r),(float)(2*r),(float)(2*r));
        }
        void Effects(int tick)
        {
            double scale=w/1280.0;
            double power=s.Cam.Push;
            if(power>.01)
            {
                for(int i=0;i<50;i++)
                {
                    int d=i%2==0 ? -1:1;
                    double phase=(Noise(i*134+21)+s.Time*(1+Noise(i+47)*1.6))%1;
                    double x=d*(.327+.234*phase)*w;
                    double y=(Noise(i+38)-.31)*1.49*h*(.68+phase*.38);
                    double a=power*Math.Sin(Math.PI*phase);
                    double l=.04+.137*Noise(i*77);
                    Stroke(i%3==0 ? Aqua : Milk,(int)(a*128),(.9+Noise(i)*2.5)*scale,
                        .5*w+x,.3*h+y,.5*w+x*(1+l),.3*h+y*(1+l));
                }
            }
            for(int d=-1;d<=1;d+=2)
            {
                double jet=s.Held?.47+.53*power:power*power*.45;
                V root=Project(P(.61*d,.371,-1.838));
                double flicker=.92+.068*Math.Sin(s.Time*87.0+d);
                for(int i=0;i<6;i++)Disk(0x3adedc,12,root.X,root.Y,(12+4*i)*scale);
                if(jet>.01)
                {
                    V tip=Project(P(.61*d,.332,-1.846-1.113*jet*flicker));
                    for(int j=0;j<4;j++)
                    {
                        double k=1-j*.20;
                        V a=Project(P(.61*d-.19*k,.368,-1.83)),b=Project(P(.61*d+.19*k,.368,-1.83));
                        int color=new int[]{0x5375ff,0x26e8ff,Aqua,0xf5ffdb}[j];
                        Poly(color,98+j*34,Pt(a),Pt(b),Pt(root+(tip-root)*k));
                    }
                }
                if(!s.Sparks)continue;
                double slip=Clamp(Math.Abs(s.Slip)/.34);
                V contact=P(.93*d,.024,-1.225);
                for(int k=0;k<24;k++)
                {
                    int key=k+73*d;
                    double u=(Noise(27+key)+s.Time*(3+Noise(key-1)))%1;
                    V dir=flatSide(s.RoadYaw)*(d*(.05+.39*Noise(key*41))-.43*s.Slip)
                        +V.Up*(Noise(key*13)*.45*(1-u))-V.Heading(s.RoadYaw)*(1.25+.71*Noise(key*3));
                    V p=Project(contact+dir*u),q=Project(contact+dir*(u+.067));
                    if(k%3==0)Disk(0xbe98ae,(int)(slip*(1-u)*46),p.X,p.Y,(7+34*u)*scale);
                    else Stroke(k%2==0?Sun:Milk,(int)(slip*(1-u)*254),scale*(1.7+Noise(k)),
                        p.X,p.Y,q.X,q.Y);
                }
            }
            g.ScaleTransform((float)scale,(float)scale);
        }
        static V flatSide(double a) {return V.Up.Cross(V.Heading(a));}
        void Label(string text,float x,float y,float size,int color,bool mono=false,bool italic=false,
                   bool alignRight=false)
        {
            using(var font=new Font(mono?"Consolas":"Arial",size,FontStyle.Bold |
                (italic ? FontStyle.Italic : FontStyle.Regular),GraphicsUnit.Pixel))
            using(var brush=new SolidBrush(Ink(color)))
            using(var fmt=new StringFormat(StringFormat.GenericTypographic))
            {
                if(alignRight)fmt.Alignment=StringAlignment.Far;
                g.DrawString(text,font,brush,x,y,fmt);
            }
        }
        string Num(double x,string pattern) {return x.ToString(pattern,CultureInfo.InvariantCulture);}
        void Hud(int tick)
        {
            const int plum=0x19172c, fog=0xc9c8df, white=0xfff9ed;
            Poly(plum,235,new PointF(0,24),new PointF(297,24),new PointF(270,99),new PointF(0,99));
            for(int i=0;i<3;i++)
            {
                float x=33+i*13;
                Poly(i==0?Sun:Aqua,255,new PointF(x,44),new PointF(x+10,44),
                    new PointF(x-2,76),new PointF(x-12,76));
            }
            Label("WAKEBEND",80,32,32,white,false,true);
            Label("C#  /  CAMERA STUDY",82,69,16,Aqua,true);
            Poly(plum,235,new PointF(1004,24),new PointF(1280,24),
                 new PointF(1280,99),new PointF(979,99));
            Stroke(s.Held?Sun:Aqua,255,5,1004,24,979,99);
            Label(s.Caption.ToUpperInvariant(),1243,30,33,white,false,true,true);
            Label(s.Detail,1242,69,17,s.Held?Sun:Aqua,true,false,true);
            Poly(plum,218,new PointF(0,599),new PointF(374,599),new PointF(341,690),new PointF(0,690));
            Label("BOOM",30,612,17,fog,true);
            Label("V-FOV",151,612,17,fog,true);
            bool jump=s.Time>=6.5 && s.Time<8.03;
            Label(jump?"AIR":"SLIP",252,612,17,fog,true);
            Label(Num(s.Cam.Boom,"0.00")+"m",30,638,30,white,true);
            Label(Num(s.Cam.VerticalFov,"0.0")+"°",151,638,30,Aqua,true);
            Label(jump ? Num(s.Air,"0.00")+"m": Num(s.Slip/Rad,"+0;-0;0")+"°",
                  252,638,30,Sun,true);
            Poly(plum,218,new PointF(940,599),new PointF(1280,599),new PointF(1280,690),new PointF(907,690));
            Label("BOOST MIX",971,610,17,fog,true);
            Label(Num(s.Cam.Push*100,"0")+"%",1242,609,19,s.Held?Sun:Aqua,true,false,true);
            Stroke(fog,96,1,959,670,1240,670);
            PointF[] trace=new PointF[141];
            for(int i=0;i<=140;i++)
            {
                int n=Math.Max(0,tick-4*(140-i));
                trace[i]=new PointF(959+2*i,670-(float)Line.Shots[n].Cam.Push*30);
                if(i<140 && Line.Shots[n].Held)Stroke(Sun,210,3,959+2*i,679,961+2*i,679);
            }
            using(var p=new Pen(Ink(Aqua),3))g.DrawLines(p,trace);
            Disk(white,255,1239,trace[140].Y,5);
            Stroke(white,70,3,0,717,1280,717);
            Stroke(Aqua,245,4,0,717,1280.0*s.Time/Line.Seconds,717);
        }
    }
}
