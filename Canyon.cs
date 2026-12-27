using System;

namespace Wakebend
{
    partial class Frame
    {
        const int Aqua=0x42ffdf, Sun=0xffc745, Milk=0xffedd3, Purple=0x352447;
        static V Point(double z,double x,double y) {return new V(Line.Center(z)+x,y,z);}
        static V RockRing(double x,double z,double radius,double y,int index, int seed)
        {
            double ang=(index%8)*Math.PI/4+Noise(seed)*.56;
            double r=radius*(.84+Noise(seed*13+index%8)*.32);
            return new V(x+r*Math.Sin(ang),y,z+r*Math.Cos(ang));
        }
        void Mesa(double x,double z,double r,double height,int seed)
        {
            double[] levels={-.6,height*.18,height*.25,height*.64,height*.72,height*.94,height};
            double[] radii={1.22,.91,.82,.75,.79,.67,.60};
            int[] tones={0xae545d,0xdd765c,0xb14949,0xd36855,0xb95348,0xffae6e};
            for(int i=0;i<8;i++)
            {
                double d=.10+.8*(1+Math.Cos(Math.PI*(i+.7)/4+1.1))*.5;
                for(int j=0;j<6;j++)
                {
                    V a=RockRing(x,z,r*radii[j],levels[j],i,seed);
                    V b=RockRing(x,z,r*radii[j],levels[j],i+1,seed);
                    V c=RockRing(x,z,r*radii[j+1],levels[j+1],i+1,seed);
                    V k=RockRing(x,z,r*radii[j+1],levels[j+1],i,seed);
                    int col=Blend(tones[j],0x462043,d*.72);
                    Q(a,b,c,k,col);
                    if(j==5)Tri(c,k,new V(x,height,z),0xffbc77);
                }
            }
        }
        void Cactus(double x,double z,double scale)
        {
            int c=0x294345,k=0x457363;
            double a=.18*scale;
            Block(x,scale*1.5,z,a*1.55,3.2*scale,a*1.55,0x91ac77,c,k);
            for(int i=-1;i<=1;i+=2)
            {
                double level=(i<0?1.15:1.62)*scale;
                Block(x+i*.29*scale,level,z,a*3.8,a*1.33,a,0x75a271,c,k);
                Block(x+i*.57*scale,level+.39*scale,z,a*1.23,.95*scale,a,0x91ac77,c,k);
            }
        }
        void Balloon(double x,double y,double z,double scale)
        {
            double[] radius={.21,.50,.89,1,.89,.62,.24,0};
            double[] level={-1.25,-.95,-.43,.04,.48,.74,.86,.9};
            V v=new V(x,y,z);
            for(int i=0;i<12;i++)
            {
                int col=i%3==0?Milk:(i%3==1?0x08b5b0:0x157a94);
                for(int j=0;j<7;j++)
                {
                    V a=V.Heading(i*Math.PI/6),b=V.Heading((i+1)*Math.PI/6);
                    V lo=v+V.Up*(scale*level[j]),hi=v+V.Up*(scale*level[j+1]);
                    double r=scale*radius[j],t=scale*radius[j+1];
                    Q(lo+a*r,lo+b*r,hi+b*t,hi+a*t,Blend(col,0x392044,.46-.042*j));
                }
            }
            Block(x,y-1.56*scale,z,.30*scale,.28*scale,.32*scale,0xffc061,0x61394c,Purple);
        }
        void Desert()
        {
            double start=s.Floor.Z;
            int baseID=(int)Math.Floor(start/24);
            for(int i=baseID-2;i<=baseID+11;i++)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    int seed=371+i*67+side*27;
                    double z=i*24+Noise(seed)*12;
                    double d=8+Noise(seed+1)*11;
                    double x=Line.Center(z)+side*(17+d+Noise(seed+4)*18);
                    Mesa(x,z,d,10+Noise(seed+2)*20,seed);
                    if(Noise(seed+5)>.54)
                        Mesa(x+side*6,z+9,d*.62,18+Noise(seed+12)*20,seed+42);
                    Cactus(Line.Center(z)+side*(10+Noise(seed)*7),z,.6+Noise(seed+43)*.85);
                    if(i%5==0 && side>0)
                        Balloon(x*.43,20+Noise(seed)*7,z,3.4+2*Noise(seed+2));
                }
            }
            for(int i=(int)(start/7)-1;i<start/7+30;i++)
            {
                double z=7*i;
                for(int dir=-1;dir<=1;dir+=2)
                {
                    double x=Line.Center(z)+dir*(10+Noise(i+dir)*9);
                    double a=.32+Noise(i+3)*.75;
                    Block(x,-.13,z,2*a,1.06*a,1.55*a,0xff9458,0xb44f4c,0x803e52);
                }
            }
        }
        void Band(double z,double len,double a,double b,int color,double y)
        {
            Q(Point(z,a,y),Point(z,b,y),Point(z+len,b,y),Point(z+len,a,y),color);
        }
        void Rail(double z,int side,int i)
        {
            double x=side*7.4;
            int col=(i%4+4)%4<2 ? 0xede1c6:0xec4f39;
            Q(Point(z,x,0),Point(z+3,x,0),Point(z+3,x,.52),Point(z,x,.52),0x28243c);
            Q(Point(z,x-side*.01,.19),Point(z+3,x-side*.01,.19),
              Point(z+3,x-side*.01,.49),Point(z,x-side*.01,.49),col,.000003);
            Q(Point(z,x,.52),Point(z+3,x,.52),Point(z+3,x+side*.32,.52),Point(z,x+side*.32,.52),Milk);
            if(i%4==0)
            {
                Block(Line.Center(z)+x,.75,z,.17,1.35,.15,Milk,Purple,Purple);
                Block(Line.Center(z)+x,1.34,z,.24,.24,.24,Aqua,Aqua,Aqua);
            }
            if(i%11==0)
            {
                double fx=Line.Center(z)+side*8.19;
                Block(fx,2.56,z,.086,5.14,.12,0xaa796c,Purple,Purple);
                int color=side==1 ? 0x2ddac4:0xff9d38;
                Q(new V(fx,5.24,z), new V(fx+side*.36,4.7,z),
                  new V(fx+side*.55,1.12,z-.26), new V(fx,1.24,z),color);
                for(int j=0;j<3;j++)
                    Block(fx+side*.25,2.16+j*.4,z-.2,.47,.114,.051,Milk,Milk,Milk);
            }
        }
        void Gate(double z)
        {
            double x=Line.Center(z);
            const int deep=0x171c35;
            for(int d=-1;d<=1;d+=2)
            {
                double xx=x+d*6.69;
                Block(xx,3.14,z,.56,6.28,.84,0xa97683,deep,0x362d4d);
                Block(xx,3.06,z-.44,.14,5.20,.05,Aqua,Aqua,Aqua);
                Block(xx,.53,z,.88,1.06,1.14,0xeee6ce,0xee673f,0xa83842);
                for(int j=0;j<3;j++)Block(xx,1.79+j*.53,z-.49,.43,.17,.08,Milk,Milk,Milk);
            }
            Block(x,6.24,z,14.18,1.04,1.08,0xffc875,deep,0x5c2744);
            Block(x,5.73,z,12.91,.106,1.11,Aqua,Aqua,Aqua);
            for(int j=-7;j<=7;j++)
            {
                double a=x+j*.88,b=(Math.Abs(j)>4?.51:.30),yy=6.20;
                int col=Math.Abs(j)%3==1?Milk:Aqua;
                if(Math.Abs(j)>4)col=Sun;
                Q(new V(a-b,yy-.19,z-.56),new V(a,yy+.21,z-.56),
                  new V(a,yy+.03,z-.56),new V(a-b,yy-.37,z-.56),col);
                Q(new V(a,yy+.21,z-.56),new V(a+b,yy-.19,z-.56),
                  new V(a+b,yy-.37,z-.56),new V(a,yy+.03,z-.56),col);
            }
        }
        void Pad(double z)
        {
            Band(z-4.7,5.5,-3.36,3.36,0x12687b,.024);
            for(int d=-1;d<=1;d+=2)
            {
                Band(z-4.70,5.5,3.24*d,3.36*d,Aqua,.033);
                for(int j=0;j<3;j++)
                {
                    double at=z-.2-j*1.75;
                    Q(Point(at+.52,0,.034),Point(at-.55,2.7*d,.034),
                      Point(at-1.12,2.7*d,.034),Point(at-.05,0,.034),Aqua,.000002);
                }
            }
        }
        void Road()
        {
            double z0=s.Floor.Z;
            int start=(int)Math.Floor(z0/3);
            double z=3*(start-10);
            Q(new V(-350,-.10,z),new V(350,-.10,z),new V(350,-.10,z+430),
              new V(-350,-.10,z+430),0xe77e55);
            for(int i=start-6;i<start+91;i++)
            {
                z=i*3;
                Band(z,3,-7.6,7.6,0x403952,0);
                for(int d=-1;d<=1;d+=2)
                {
                    Band(z,3,6.72*d,7.4*d,0x24213c,.002);
                    Band(z,3,6.41*d,6.61*d,0xffdaa4,.006);
                    Band(z,3,5.89*d,6.02*d,0xe25647,.006);
                    Band(z,3,3.67*d,5.75*d,0x464057,.002);
                    if(i%3==0) Band(z,3,2.26*d,2.38*d,0xd8c8b7,.008);
                    if(i%5==0) Band(z,.11,5.33*d,6.34*d,0xf4bb85,.009);
                    Rail(z,d,i);
                    if(i<start+16)
                    {
                        for(int k=0;k<5;k++)
                        {
                            double x=Noise(713*i+k)*5.7, a=z+Noise(i*37+k)*1.35;
                            Band(a,.41+Noise(k+i)*1.19,x*d,(x+.025+Noise(i+k)*.08)*d,
                                (k%2==0?0x4a4359:0x36334e),.003);
                        }
                    }
                }
            }
            foreach(int tick in new int[]{264,1344,2448,2724})
            {
                double gz=Line.Shots[tick].Floor.Z;
                if(gz>z0-18 && gz<z0+220){ Gate(gz);Pad(gz); }
            }
            // Painted start of the synthetic jump.
            double lip=Line.Shots[1560].Floor.Z;
            if(lip>z0-12 && lip<z0+135)
                for(int j=0;j<5;j++)Band(lip-j*.78,.32,-5.4,5.4,j%2==0?Sun:Milk,.022);
        }
    }
}
