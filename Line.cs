// Wakebend | A synthetic test track, not vehicle physics.
using System;

namespace Wakebend
{
    public struct Shot
    {
        public double Time, Speed, Slip, Air, Pitch, Lane, RoadYaw;
        public V Floor;
        public View Cam;
        public bool Held, Sparks;
        public string Caption, Detail;
    }

    public static class Line
    {
        public const int Hz=240, Seconds=14;
        public static readonly Shot[] Shots=MakeTrack();

        public static double Center(double z)
        {
            return 12*Math.Sin(z*.021)-5*Math.Sin(z*.044+.4)
                   +3*Math.Cos(z*.065-.4);
        }
        public static double Tangent(double z)
        {
            return Math.Atan((Center(z+.01)-Center(z-.01))/.02);
        }
        static double Window(double t,double a,double b)
        {
            if(t<=a || t>=b) return 0;
            double x=Math.Sin(Math.PI*(t-a)/(b-a));
            return x*x;
        }
        static bool IsOn(double t)
        {
            return (t>=1.10 && t<2.80)||(t>=5.60 && t<7.35)||
                   (t>=10.20 && t<11.00)||(t>=11.35 && t<12.25);
        }
        static void Label(ref Shot s)
        {
            double t=s.Time;
            if(t<1.1)      { s.Caption="Follow";      s.Detail="PATH HEADING"; }
            else if(t<2.8) { s.Caption="Boost";       s.Detail="240 ms  /  OUT"; }
            else if(t<3.7) { s.Caption="Settle";      s.Detail="840 ms  /  BACK"; }
            else if(t<5.6) { s.Caption="Drift";       s.Detail="IGNORE BODY YAW"; }
            else if(t<6.5) { s.Caption="Boost";       s.Detail="240 ms  /  OUT"; }
            else if(t<8.2) { s.Caption="Jump";        s.Detail="DAMPED LIFT"; }
            else if(t<10.2){ s.Caption="Drift";       s.Detail="COUNTERSTEER"; }
            else if(t<11)  { s.Caption="Boost";       s.Detail="240 ms  /  OUT"; }
            else if(t<11.35){s.Caption="Settle";      s.Detail="RELEASING"; }
            else if(t<12.25){s.Caption="Re-boost";    s.Detail="FROM LIVE POSE"; }
            else           { s.Caption="Settle";      s.Detail="840 ms  /  BACK"; }
        }
        static Shot[] MakeTrack()
        {
            var cam=new Chase();
            var shots=new Shot[Seconds*Hz+1];
            double z=0, speed=23, dt=1.0/Hz;
            for(int i=0;i<shots.Length;i++)
            {
                double t=i*dt;
                bool on=IsOn(t);
                speed+=((on?37:23)-speed)*(1-Math.Exp(-dt/.35));
                if(i>0) z+=dt*speed*Math.Cos(Tangent(z));
                double left=Window(t,3.52,5.90);
                double right=Window(t,8.03,10.50);
                double u=Math.Max(0,Math.Min(1,(t-6.50)/1.20));
                double air=1.52*4*u*(1-u);
                double lane=.71*Math.Sin(t*1.62)-1.28*left+1.43*right;
                V floor=new V(Center(z)+lane,0,z);
                double travel=Tangent(z);
                // Input levels are defined on the interval starting at t.
                View v=cam.Step(i==0 ? 0 : dt,floor,travel,air,IsOn(t-dt/2));
                var s=new Shot{Time=t,Floor=floor,Speed=speed,Lane=lane,Cam=v,
                    RoadYaw=travel,Slip=.55*left-.49*right,Air=air,Held=on,
                    Pitch=.135*Math.Sin(2*Math.PI*u)-.028*Window(t,7.7,7.92),
                    Sparks=left+right>.05};
                Label(ref s);
                shots[i]=s;
            }
            return shots;
        }
    }
}
