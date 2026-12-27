// Wakebend | Camera logic only. Positions in metres, time in seconds.
// No renderer, scene, engine or fixed frame rate required.
using System;

namespace Wakebend
{
    public struct V
    {
        public readonly double X, Y, Z;
        public V(double x, double y, double z) { X=x; Y=y; Z=z; }
        public static readonly V Up = new V(0,1,0);
        public static V operator +(V a,V b) { return new V(a.X+b.X,a.Y+b.Y,a.Z+b.Z); }
        public static V operator -(V a,V b) { return new V(a.X-b.X,a.Y-b.Y,a.Z-b.Z); }
        public static V operator *(V a,double k) { return new V(a.X*k,a.Y*k,a.Z*k); }
        public double Dot(V b) { return X*b.X+Y*b.Y+Z*b.Z; }
        public V Cross(V b) { return new V(Y*b.Z-Z*b.Y,Z*b.X-X*b.Z,X*b.Y-Y*b.X); }
        public double Length { get { return Math.Sqrt(Dot(this)); } }
        public V Unit { get { return this*(1/Math.Max(1e-12,Length)); } }
        public static V Heading(double a) { return new V(Math.Sin(a),0,Math.Cos(a)); }
        public bool Finite { get { return !(Double.IsNaN(X+Y+Z)||Double.IsInfinity(X+Y+Z)); } }
    }

    public struct View
    {
        public V Eye, Aim;
        public double Boom, VerticalFov, Push, Heading, Lift;
        public bool Limited;
    }

    public sealed class Chase
    {
        public const double Attack=.24, Release=.84, Near=5.15, Far=6.46;
        const double YawLag=.086, ClearanceLag=.18;
        double yaw, push, initial, elapsed, lift, clearance;
        bool boost, ready;

        // Start a new shot on spawn, teleport or replay seek.
        public void Reset() { ready=false; }

        static double MixRate(double dt,double lag) { return 1-Math.Exp(-dt/lag); }
        static double Ease(double x) { return x*x*x*(10+x*(6*x-15)); }
        static double Wrap(double x) { return Math.Atan2(Math.Sin(x),Math.Cos(x)); }

        // roadAnchor is the floor below the car. travel is the path heading in
        // radians, NOT the chassis yaw. No spike from countersteer or chassis roll.
        // maxBoom is a caller-supplied safe horizontal distance on this shot's ray.
        public View Step(double dt,V roadAnchor,double travel,double airborne,
                         bool pressed,double maxBoom=Double.PositiveInfinity)
        {
            if (!roadAnchor.Finite || Double.IsNaN(dt+travel+airborne) ||
                Double.IsInfinity(dt+travel+airborne) || dt<0 ||
                Double.IsNaN(maxBoom) || maxBoom<0)
                throw new ArgumentOutOfRangeException("Invalid chase sample");

            airborne=Math.Max(0,airborne);
            if (!ready)
            {
                yaw=Wrap(travel); lift=airborne; clearance=Math.Min(maxBoom,Far);
                ready=true; boost=false; push=initial=elapsed=0;
            }
            if (pressed!=boost)
            {
                // Re-trigger from the current pose, even halfway through recovery.
                initial=push; elapsed=0; boost=pressed;
            }
            elapsed+=dt;
            double t=Math.Min(1,elapsed/(boost ? Attack : Release));
            push=initial+((boost ? 1 : 0)-initial)*Ease(t);
            yaw=Wrap(yaw+Wrap(travel-yaw)*MixRate(dt,YawLag));
            lift+=(airborne-lift)*MixRate(dt,.105);

            // Only the return may lag. Never spend a frame past the supplied cap.
            double cap=Math.Min(maxBoom,Far);
            clearance=Math.Min(cap,clearance+(cap-clearance)*MixRate(dt,ClearanceLag));
            double wanted=Near+(Far-Near)*push;
            double boom=Math.Min(wanted,clearance);
            V f=V.Heading(yaw);
            return new View {
                Eye=roadAnchor-f*boom+V.Up*(2.38+.21*push+.43*lift),
                Aim=roadAnchor+f*3.05+V.Up*(.45+.57*lift),
                Boom=boom, VerticalFov=49+7*push, Push=push,
                Heading=yaw, Lift=lift, Limited=boom<wanted-1e-5
            };
        }
    }
}
