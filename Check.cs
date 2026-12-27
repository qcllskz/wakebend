using System;
using System.Globalization;
using System.IO;

namespace Wakebend
{
    static class Check
    {
        static int assertions;
        static readonly V Origin=new V(0,0,0);
        static void Require(bool ok,string why)
        {
            if(!ok) throw new Exception(why);
            assertions++;
        }
        static bool Near(double x,double y) { return Math.Abs(x-y)<1e-8; }
        static View Tick(Chase c,double dt,bool held)
        {
            return c.Step(dt,Origin,0,0,held);
        }
        static void Timing(int fps)
        {
            var c=new Chase();
            double step=1.0/fps;
            var v=Tick(c,0,false);
            double ext=0,back=0;
            for(int i=1;i<=fps;i++)
            {
                var next=Tick(c,step,true);
                Require(next.Boom>=v.Boom-1e-10 && next.Boom<=Chase.Far+1e-10,"extend");
                if(next.Push>=1-1e-10 && ext==0) ext=i*step;
                v=next;
            }
            Require(Near(v.VerticalFov,56) && Near(v.Boom,6.46),"peak");
            for(int i=1;i<=fps;i++)
            {
                var next=Tick(c,step,false);
                Require(next.Boom<=v.Boom+1e-10 && next.Boom>=Chase.Near-1e-10,"return");
                if(next.Push<=1e-10 && back==0) back=i*step;
                v=next;
            }
            Require(Near(v.VerticalFov,49) && Near(v.Boom,5.15),"at rest");
            Require(ext>=Chase.Attack-1e-8 && ext<Chase.Attack+step,"rise clock");
            Require(back>=Chase.Release-1e-8 && back<Chase.Release+step,"return clock");
            Console.WriteLine("{0,3} Hz: first end frame {1:F3} s out, {2:F3} s back",fps,ext,back);
        }
        static void Interrupt()
        {
            var c=new Chase();
            Tick(c,.24,true);
            var before=Tick(c,.35,false);
            var after=Tick(c,0,true);
            Require(before.Push>0 && before.Push<1,"mid-return");
            Require(Near(before.Push,after.Push) && Near((before.Eye-after.Eye).Length,0),"pose pop");
            Require(Near(Tick(c,.24,true).Push,1),"retrigger");
            Console.WriteLine("Re-trigger at 350 ms: boom {0:F4} -> {1:F4} m",before.Boom,after.Boom);
            var v=c.Step(0,Origin,0,0,true,3.9);
            Require(v.Limited && Near(v.Boom,3.9),"immediate retract");
            v=Tick(c,.01,true);
            Require(v.Limited && v.Boom<4.2 && v.Boom>3.9,"smooth clearance release");
            c.Reset();
            Require(Near(Tick(c,0,false).Boom,5.15),"teleport reset");
            bool rejected=false;
            try { Tick(c,-1,false); } catch(ArgumentOutOfRangeException) {rejected=true;}
            Require(rejected,"bad dt");
        }
        static void Heading()
        {
            var c=new Chase();
            double rad=Math.PI/180;
            var a=c.Step(0,Origin,179*rad,0,false);
            var b=c.Step(.05,Origin,-179*rad,0,false);
            Require((a.Eye-b.Eye).Length<.15,"wrap took long arc");
            Require((a.Eye-b.Eye).Length>.01,"heading did not move");
            var other=new Chase();
            other.Step(0,Origin,179*rad,0,false);
            other.Step(.02,Origin,-179*rad,0,false);
            var d=other.Step(.03,Origin,-179*rad,0,false);
            Require((b.Eye-d.Eye).Length<1e-9,"heading timestep");
        }
        static void Playback()
        {
            double lowerEdge=0, maxSlip=0,edge=0,air=0,minY=1,maxY=0,peakLift=0;
            foreach(var s in Line.Shots)
            {
                var v=s.Cam;
                V f=(v.Aim-v.Eye).Unit, right=V.Up.Cross(f).Unit, up=f.Cross(right);
                V p=s.Floor+V.Up*(s.Air+.55)-v.Eye;
                double half=p.Dot(f)*Math.Tan(v.VerticalFov*Math.PI/360);
                double x=.5+.5*p.Dot(right)/(half*16/9), y=.5-.5*p.Dot(up)/half;
                maxSlip=Math.Max(maxSlip,Math.Abs(s.Slip)*180/Math.PI);
                air=Math.Max(air,s.Air); peakLift=Math.Max(peakLift,v.Lift*.43);
                edge=Math.Max(edge,Math.Abs(x-.5));minY=Math.Min(minY,y);maxY=Math.Max(maxY,y);
                Require(v.Eye.Finite && v.Aim.Finite && p.Dot(f)>0,"non-finite pose");
                Require(x>.49 && x<.51 && y>.40 && y<.86,"framing");
                Require(Near(right.Y,0),"horizon");
                // Conservative low points at rear diffuser, tires and splitter.
                V h=V.Heading(s.RoadYaw+s.Slip);
                V nose=h*Math.Cos(s.Pitch)+V.Up*Math.Sin(s.Pitch);
                V side=V.Up.Cross(h), roof=nose.Cross(side);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    V floor=s.Floor+V.Up*s.Air-v.Eye;
                    foreach(var sample in new V[]{side*(sign*.70)+roof*.159-nose*1.82,
                           side*(sign*1.058)-nose*1.08,side*(sign*1.058)+nose*1.08,
                           side*(sign*.85)+nose*1.61+roof*.165})
                    {
                        V pt=floor+sample;
                        double baseY=.5-.5*pt.Dot(up)/(pt.Dot(f)*Math.Tan(v.VerticalFov*Math.PI/360));
                        lowerEdge=Math.Max(lowerEdge,baseY);
                        Require(baseY<.99 && baseY>0,"low edge crop");
                    }
                }
            }
            Require(air>1.5 && peakLift<.66 && maxSlip>31,"scenario");
            Console.WriteLine("Track: {0} poses, slip to {1:F1} deg, jump {2:F2} m, peak filtered eye lift {3:F3} m",Line.Shots.Length,maxSlip,air,peakLift);
            Console.WriteLine("Car marker: max |x-0.5| {0:F6}, y {1:F4} to {2:F4} (16:9)",edge,minY,maxY);
            Console.WriteLine("Lowest of 8 chassis probes: y {0:F4} (top = 0, bottom = 1)",lowerEdge);
            Require(Near(Line.Shots[322].Cam.Boom,Chase.Far),"first hold");
            Require(Near(Line.Shots[874].Cam.Boom,Chase.Near),"first release");
            Require(Near(Line.Shots[Line.Seconds*Line.Hz].Cam.Push,0),"last settle");
        }
        public static int Main()
        {
            CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
            foreach(int hz in new int[]{30,60,120}) Timing(hz);
            Interrupt(); Heading(); Playback();
            Console.WriteLine("PASS: {0} assertions, C# only; no Unity or device results implied.",assertions);
            return 0;
        }
    }
}
