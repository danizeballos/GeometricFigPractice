using System;
using System.Collections.Generic;
using System.Text;

namespace FigGeometricas
{
    class Triangulo
    {
        public double CatOp
        {
            get
            {
                return catOp;
            }
            set { this.catOp = value; }
        }
        public double CatAd
        {
            get
            {
                return catAd ;
            }
            set { this.catAd = value; }
        }
        public double hipotenusa()
        {
            double h=0;
            h = Math.Sqrt(Math.Pow(this.catOp, 2) + Math.Pow(this.catAd, 2));
            return h;
        }

        private double perimetro()
        {
            double p = 0;
            p = this.catAd+this.catOp+hipotenusa();
            return p;
        }
        private double area()
        {
            double a = 0;
            a = (catOp + catAd)/2;
            return a;
        }

        public void mostrar()
        {
            Console.WriteLine("Hipotenusa:" + this.hipotenusa());
            Console.WriteLine("Area:" + this.area());
            Console.WriteLine("Perimetro:" + this.perimetro());
        }

        private double catOp, catAd;
   
    }
}
