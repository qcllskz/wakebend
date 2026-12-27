using System;
using System.IO;
using System.Threading.Tasks;
using System.Globalization;
namespace Wakebend
{
    static class Reel
    {
        // Reel <width> preview <seconds...> or Reel <width> pipe <fps>
        public static int Main(string[] args)
        {
            if(args.Length<3)return 2;
            int w=int.Parse(args[0]);
            if(w<320||w>2560||w%16!=0)return 2;
            if(args[1]=="preview")
            {
                Directory.CreateDirectory("out");
                using(var f=new Frame(w))
                    for(int i=2;i<args.Length;i++)
                    {
                        int n=(int)Math.Round(Line.Hz*double.Parse(args[i],CultureInfo.InvariantCulture));
                        f.Draw(n);f.Save(Path.Combine("out","shot-"+n+".png"));
                    }
                return 0;
            }
            int fps=int.Parse(args[2]);
            if(args[1]!="pipe"||fps<=0||Line.Hz%fps!=0)return 2;
            int count=Line.Seconds*fps;
            int step=Line.Hz/fps;
            const int batch=4;
            byte[][] buf=new byte[batch][];
            var frames=new Frame[batch];
            try
            {
                for(int i=0;i<batch;i++)
                {
                    frames[i]=new Frame(w);
                    buf[i]=new byte[w*(w*9/16)*4];
                }
                using(Stream file=Console.OpenStandardOutput())
                    for(int start=0;start<count;start+=batch)
                    {
                        int n=Math.Min(batch,count-start);
                        Parallel.For(0,n,i=>{
                            frames[i].Draw((start+i)*step);
                            frames[i].Copy(buf[i]);
                        });
                        for(int j=0;j<n;j++)file.Write(buf[j],0,buf[j].Length);
                    }
            }
            finally { foreach(var f in frames)if(f!=null)f.Dispose(); }
            return 0;
        }
    }
}
