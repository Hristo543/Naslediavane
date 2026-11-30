using System;

namespace naslediavane1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Curcle cur1 = new Curcle();
            cur1.Vuvradius();

            Console.WriteLine($"{cur1.Printcurcle()}");
            Console.WriteLine(".........");
            Con con1 = new Con(4,2);
            con1.Vuvedih();
            Console.WriteLine($"{ con1.PrintScon()}");
            Console.WriteLine(".........");
            Cilinder cil1=new Cilinder();
            cil1.vuvedicilin();
            cil1.SCilinder();
        }   
   
    }
    class Curcle
    {
        protected int radius;
        public Curcle()
        {
            radius = 0;


        }
        public Curcle(int radius)
        {
            this.radius = radius;


        }
        public int Radius
        {
            get { return radius; }
            set { radius = value; }

        }
        public void Vuvradius()
        {
            Console.WriteLine("Radius=");
            radius = int.Parse(Console.ReadLine());

        }
        public double Printcurcle()
        {
            double S = 2 * Math.PI * Math.Pow(2, Radius);
            return S;
        }
    }
        class Con : Curcle
        {
            protected int h;
            public Con():base() {

                h = 0;
            }
            public Con(int radius,int h):base(radius)
            {
                this.h = h;
            }
            public int H
            {
                get { return h; }

                set { h = value; }
            }
            public void Vuvedih()
            {
                base.Vuvradius();

            Console.WriteLine("h=");
            h = int.Parse(Console.ReadLine());
            }
        public double PrintScon()
        {
            double S = (1.0 / 3.0) * Math.PI *(Radius*Radius) * H;
            return S;
        }

    }

    class Cilinder : Curcle
    {
        protected int hc;
        public Cilinder() : base()
        {
            hc = 0;
        }
        public Cilinder(int radius, int hc) : base(radius)
        {
            this.hc = hc;

        }
        public int Hc
        {
            get { return hc; }
            set { hc = value; }
        }
        public void vuvedicilin()
        {
            base.Vuvradius();
            hc = int.Parse(Console.ReadLine());

        }
        public double SCilinder()
        {
            double S = Math.PI * Math.Pow(2, radius) * hc;
            Console.WriteLine($"obem na cilinder e = {S}");
            return S;
        }
    }
}








