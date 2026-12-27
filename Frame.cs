// Small CPU renderer for the camera study. No engine or image assets required.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Wakebend
{
    partial class Frame : IDisposable
    {
        readonly int w,h;
        readonly int[] pixels;
        readonly float[] depth;
        readonly V[] raw=new V[4], clipped=new V[8];
        readonly V[] verts=new V[8];
        readonly Bitmap canvas;
        GCHandle pin;
        Shot s;
        V eye,fwd,right,up;
        double focal;
        Graphics g;
        const double Rad=Math.PI/180;
        public Frame(int width)
        {
            w=width; h=width*9/16;
            pixels=new int[w*h]; depth=new float[w*h];
            pin=GCHandle.Alloc(pixels,GCHandleType.Pinned);
            canvas=new Bitmap(w,h,w*4,PixelFormat.Format32bppRgb,pin.AddrOfPinnedObject());
        }
        public void Dispose() { canvas.Dispose(); pin.Free(); }
        static double Clamp(double x) { return x<0 ? 0 : x>1 ? 1:x; }
        static Color Ink(int c,int alpha=255) {return Color.FromArgb(alpha,(c>>16)&255,(c>>8)&255,c&255);}
        static int Blend(int a,int b,double f)
        {
            f=Clamp(f); double t=1-f;
            return ((int)(((a>>16)&255)*t+((b>>16)&255)*f)<<16) |
                   ((int)(((a>>8)&255)*t+((b>>8)&255)*f)<<8) |
                   (int)((a&255)*t+(b&255)*f);
        }
        static double Noise(int n)
        {
            uint x=unchecked((uint)n*747796405u+2891336453u);
            x=unchecked(((x>>((int)(x>>28)+4))^x)*277803737u);
            return ((x>>22)^x)/4294967296.0;
        }
        V Camera(V p)
        {
            V a=p-eye; return new V(a.Dot(right),a.Dot(up),a.Dot(fwd));
        }
        V Screen(V p)
        {
            double k=focal/p.Z;
            return new V(w*.5+p.X*k,h*.5-p.Y*k,1/p.Z);
        }
        V Project(V p) {return Screen(Camera(p));}
        static PointF Pt(V p) {return new PointF((float)p.X,(float)p.Y);}
        void Triangle(V a,V b,V c,int color,double bias)
        {
            double x0=a.X,y0=a.Y;
            double xa=b.X-x0, xb=c.X-x0, ya=b.Y-y0, yb=c.Y-y0;
            double den=xa*yb-xb*ya;
            if(Math.Abs(den)<.02) return;
            int top=Math.Max(0,(int)Math.Ceiling(Math.Min(a.Y,Math.Min(b.Y,c.Y))-.5));
            int end=Math.Min(h,(int)Math.Ceiling(Math.Max(a.Y,Math.Max(b.Y,c.Y))-.5));
            if(top>=end) return;
            double dx=((b.Z-a.Z)*yb-(c.Z-a.Z)*ya)/den;
            double dy=((c.Z-a.Z)*xa-(b.Z-a.Z)*xb)/den;
            V p=a,q=b,r=c,tmp;
            if(p.Y>q.Y){tmp=p;p=q;q=tmp;} if(q.Y>r.Y){tmp=q;q=r;r=tmp;}
            if(p.Y>q.Y){tmp=p;p=q;q=tmp;}
            double m=(r.X-p.X)/(r.Y-p.Y);
            double l=p.Y==q.Y ? 0:(q.X-p.X)/(q.Y-p.Y);
            double k=r.Y==q.Y ? 0:(r.X-q.X)/(r.Y-q.Y);
            for(int y=top;y<end;y++)
            {
                double cy=y+.5;
                double x1=p.X+(cy-p.Y)*m;
                double x2=cy<q.Y ? p.X+(cy-p.Y)*l : q.X+(cy-q.Y)*k;
                int i=Math.Max(0,(int)Math.Ceiling(Math.Min(x1,x2)-.5));
                int j=Math.Min(w,(int)Math.Ceiling(Math.Max(x1,x2)-.5));
                if(i>=j) continue;
                double z=a.Z+(i+.5-x0)*dx+(cy-y0)*dy+bias;
                int at=y*w+i, last=y*w+j;
                for(;at<last;at++,z+=dx)
                {
                    if(z>depth[at]) {pixels[at]=color;depth[at]=(float)z;}
                }
            }
        }
        void Q(V a,V b,V c,V d,int color,double bias=0)
        {
            raw[0]=Camera(a);raw[1]=Camera(b);raw[2]=Camera(c);raw[3]=Camera(d);
            int n=0;
            const double near=.28;
            V prev=raw[3];
            for(int i=0;i<4;i++)
            {
                V next=raw[i];
                if((next.Z>=near)!=(prev.Z>=near))
                    clipped[n++]=prev+(next-prev)*((near-prev.Z)/(next.Z-prev.Z));
                if(next.Z>=near)clipped[n++]=next;
                prev=next;
            }
            if(n<3) return;
            int xl=0,xr=0,yt=0,yb=0;
            double z=0;
            for(int i=0;i<n;i++)
            {
                V p=Screen(clipped[i]); verts[i]=p; z+=clipped[i].Z;
                if(p.X<0)xl++; if(p.X>w)xr++; if(p.Y<0)yt++; if(p.Y>h)yb++;
            }
            if(xl==n || xr==n || yt==n || yb==n)return;
            double fog=Clamp((z/n-10)/255);
            if(fog>0) color=Blend(color,0xffb080,Math.Pow(fog,.81)*.98);
            for(int i=1;i<n-1;i++)Triangle(verts[0],verts[i],verts[i+1],color,bias);
        }
        void Tri(V a,V b,V c,int color,double bias=0) { Q(a,b,c,c,color,bias); }
        void Box(V center,V side,V above,V forward,int top,int front,int flank)
        {
            V a=center-side-above-forward,b=a+side*2,c=b+forward*2,d=a+forward*2,u=above*2;
            Q(a,b,b+u,a+u,front);Q(d,c,c+u,d+u,front);
            Q(a,d,d+u,a+u,flank);Q(b,c,c+u,b+u,flank);
            Q(a+u,b+u,c+u,d+u,top);Q(a,b,c,d,front);
        }
        void Block(double x,double y,double z,double width,double height,double length,int top,int front,int side)
        {
            Box(new V(x,y,z),new V(width*.5,0,0),new V(0,height*.5,0),new V(0,0,length*.5),top,front,side);
        }
        void Sky()
        {
            double horizon=(.5+focal*fwd.Y/Math.Sqrt(1-fwd.Y*fwd.Y)/h);
            V sun=Project(eye+new V(.20,.113,1)*1000);
            int band=Math.Min(h,(int)((horizon+.12)*h));
            for(int y=0;y<h;y++)
            {
                double a=Clamp((horizon-(double)y/h)/.35);
                int sky=a<.36 ? Blend(0xffd581,0xfc906c,a/.36):
                                Blend(0xfc906c,0x73579e,(a-.36)/.64);
                if(y>=band)sky=0xcb6859;
                double cy=(y+.5-sun.Y)/h;
                for(int x=0;x<w;x++)
                {
                    double cx=(x+.5-sun.X)/h, rr=cx*cx+cy*cy;
                    int col=sky;
                    if(rr<.29)col=Blend(col,0xffe899,.79/(1+40*rr)-.058);
                    if(rr<.00325)col=0xfff7cf;
                    pixels[y*w+x]=col;
                }
            }
            for(int layer=0;layer<3;layer++)
            {
                double shift=(Math.Atan2(fwd.X,fwd.Z)*focal*1.09+eye.X*(.23+layer*.07));
                double wid=w*(.074-layer*.01);
                int start=(int)Math.Floor(shift/wid);
                int color=new int[]{0xf59b7b,0xe58777,0xcf6966}[layer];
                for(int i=start-1;i<start+26;i++)
                {
                    double x=wid*i-shift;
                    Func<int,double> ridge=k=>h*(horizon+.038+layer*.009-
                        (.034+Noise(140*layer+k)*(.10-.013*layer)));
                    double y1=ridge(i), y2=ridge(i+1);
                    int x0=Math.Max(0,(int)x),x1=Math.Min(w,(int)(x+wid)+1);
                    for(int col=x0;col<x1;col++)
                    {
                        double frac=Clamp((col-x)/wid);
                        int y0=(int)(y1+frac*(y2-y1));
                        for(int y=Math.Max(0,y0);y<band;y++)pixels[y*w+col]=color;
                    }
                }
            }
        }
        public void Draw(int tick)
        {
            s=Line.Shots[tick];eye=s.Cam.Eye;
            fwd=(s.Cam.Aim-eye).Unit; right=V.Up.Cross(fwd).Unit;up=fwd.Cross(right);
            focal=.5*h/Math.Tan(s.Cam.VerticalFov*Rad*.5);
            Array.Clear(depth,0,depth.Length);
            Sky(); Desert(); Road(); Car();
            using(g=Graphics.FromImage(canvas))
            {
                g.SmoothingMode=SmoothingMode.AntiAlias;
                g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                Effects(tick);
                Hud(tick);
            }
        }
        public void Save(string path){canvas.Save(path,ImageFormat.Png);}
        public void Copy(byte[] buffer){Buffer.BlockCopy(pixels,0,buffer,0,buffer.Length);}
    }
}
