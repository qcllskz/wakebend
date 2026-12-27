// Original miniature rally chassis. Everything built from local primitives.
using System;
namespace Wakebend
{
    partial class Frame
    {
        V anchor, bodyF, bodyR, bodyU;
        V P(double x,double y,double z) { return anchor+bodyR*x+bodyU*y+bodyF*z; }
        void Part(double x,double y,double z,double width,double height,double length,
                  int top,int end,int side)
        {
            Box(P(x,y,z),bodyR*(width*.5),bodyU*(height*.5),bodyF*(length*.5),top,end,side);
        }
        void Wheel(int d,int axle)
        {
            double x=.88*d,z=axle*1.08, spin=s.Floor.Z/.36;
            V center=P(x,.367,z);
            V side=bodyR*(d*.178);
            V hub=center+side;
            const int count=16;
            for(int i=0;i<count;i++)
            {
                double a=i*2*Math.PI/count,b=(i+1)*2*Math.PI/count;
                V u=bodyU*Math.Cos(a)+bodyF*Math.Sin(a);
                V v=bodyU*Math.Cos(b)+bodyF*Math.Sin(b);
                Q(hub+u*.36,hub+v*.36,center+v*.36-side,center+u*.36-side,
                  Blend(0x121125,0x40344c,Clamp(.28+.7*Math.Cos(a))));
                Tri(hub,hub+u*.36,hub+v*.36,0x201d34);
                Q(hub+u*.23,hub+v*.23,hub+v*.195,hub+u*.195,0xffb362,.00002);
                Tri(hub,hub+u*.09,hub+v*.09,Aqua,.00004);
            }
            for(int k=0;k<5;k++)
            {
                double a=spin+2*Math.PI*k/5;
                V u=bodyU*Math.Cos(a)+bodyF*Math.Sin(a);
                V v=bodyU*Math.Cos(a+.44)+bodyF*Math.Sin(a+.44);
                Q(hub+u*.195,hub+v*.195,hub+v*.08,hub+u*.08,0xb06a4b,.00003);
            }
        }
        void Car()
        {
            V flat=V.Heading(s.RoadYaw+s.Slip);
            anchor=s.Floor+V.Up*s.Air;
            bodyF=flat*Math.Cos(s.Pitch)+V.Up*Math.Sin(s.Pitch);
            bodyR=V.Up.Cross(flat); bodyU=bodyF.Cross(bodyR);
            V shadow=s.Floor+V.Up*.039;
            for(int j=0;j<24;j++)
            {
                double a=j*Math.PI/12,b=(j+1)*Math.PI/12;
                Tri(shadow,shadow+flat*(Math.Cos(a)*1.96)+bodyR*(Math.Sin(a)*1.32),
                    shadow+flat*(Math.Cos(b)*1.96)+bodyR*(Math.Sin(b)*1.32),
                    Blend(0x20192f,0x383049,s.Air/1.7));
            }
            const int teal=0x079f9d, dark=0x171533, navy=0x2e2644, azure=0x1ce2cb;
            Part(0,.285,0,1.69,.24,3.21,navy,dark,navy);
            Part(0,.53,0,1.74,.36,3.30,azure,teal,0x087c8b);
            Part(0,.67,.05,1.91,.22,3.29,Aqua,0x007b81,teal);
            Part(0,.72,-1.371,1.97,.19,.59,azure,azure,teal);
            Part(0,.775,.165,1.69,.10,1.98,teal,navy,dark);
            // Rear glass, roof and bonnet
            Q(P(-.794,.81,-.84),P(.794,.81,-.84),P(.636,1.242,-.455),P(-.636,1.242,-.455),0x2b2142);
            Q(P(-.688,1.07,-.60),P(.688,1.07,-.60),P(.636,1.242,-.455),P(-.636,1.242,-.455),0x614268,.00008);
            Q(P(-.80,.81,1.12),P(.80,.81,1.12),P(.64,1.242,.55),P(-.64,1.242,.55),0x825269);
            Part(0,1.24,.045,1.335,.082,1.058,Aqua,azure,teal);
            Part(0,1.286,.045,.287,.018,1.065,Milk,Milk,Milk);
            Part(0,.786,1.425,.287,.028,.625,Milk,Milk,Milk);
            Part(0,.451,-1.63,1.864,.29,.135,dark,navy,navy);
            Part(0,.674,-1.682,1.66,.176,.064,navy,dark,navy);
            Part(0,.291,-1.58,1.344,.212,.31,navy,dark,dark);
            Part(0,.521,-1.707,.475,.154,.039,teal,0xffcd65,0xdd7651);
            for(int i=-2;i<=2;i++)Part(.058*i,.521,-1.731,.035,.091,.02,navy,navy,navy);
            for(int d=-1;d<=1;d+=2)
            {
                Wheel(d,-1);Wheel(d,1);
                Q(P(d*.80,.81,-.84),P(d*.80,.81,1.12),P(d*.641,1.242,.55),P(d*.641,1.242,-.455),navy);
                Q(P(d*.854,.81,-.97),P(d*.67,1.252,-.488),P(d*.543,1.254,-.489),
                  P(d*.624,.81,-.88),d>0?teal:azure);
                Q(P(d*.849,.81,-.915),P(d*.67,1.253,-.467),P(d*.66,1.253,-.29),
                  P(d*.826,.81,-.61),teal);
                Part(d*.87,.75,1.05,.367,.11,.842,azure,teal,teal);
                Part(d*.87,.75,-1.092,.367,.11,.87,Aqua,teal,teal);
                Part(d*.933,.88,.68,.25,.112,.204,Sun,0xdb5534,0xe57747);
                Part(d*.926,.326,.04,.129,.138,1.268,teal,dark,0x04958c);
                Part(d*.88,.559,.04,.043,.109,1.192,Milk,Sun,Sun);
                for(int k=0;k<3;k++)
                {
                    double l=d*(.39+.15*k);
                    Part(l,.68,-1.722,.115,.097,.025,0xff5a3e,0xff3e49,0xda3659);
                    Part(l,.695,-1.74,.095,.03,.008,Milk,0xffc481,Milk);
                    Part(d*(.062+.135*k),.275,-1.739,.057,.159,.126,navy,0x473755,navy);
                }
                Part(.49*d,.912,-1.386,.095,.242,.153,navy,dark,navy);
                Part(1.02*d,1.062,-1.406,.067,.222,.438,Sun,0xf59d38,0xeb6537);
                // Twin square tailpipes
                Part(.61*d,.371,-1.692,.319,.196,.176,0x9087a0,0x645071,navy);
                Part(.61*d,.371,-1.79,.234,.126,.027,dark,0x0c1022,dark);
                Part(.61*d,.371,-1.812,.169,.051,.013,Aqua,Aqua,Aqua);
            }
            Part(0,1.052,-1.40,2.052,.08,.295,0x3c3557,dark,navy);
            Part(0,1.067,-1.55,1.981,.044,.04,azure,azure,azure);
            Part(0,1.109,-1.40,.286,.036,.38,Sun,0xff8739,Sun);
            Part(-.78,1.075,-1,.021,.558,.026,dark,dark,dark);
            Part(-.78,1.376,-1,.081,.081,.077,Milk,Sun,0xe96743);
        }
    }
}
