using System;
using System.Collections.Generic;
using System.Text;

namespace FigGeometricas
{
    class Rectangulo
    {
        public double Largo
        {
            get
                {
                return largo;
                }
           set { this.largo = value; }
        }

        public double Ancho
        {
            get
            {
                return ancho;
            }
            set { this.ancho = value; }
        }

        public double perimetro()
        {
            double p = 0;
            p = 2 * largo + 2 * ancho;
            return p;
        }
        public double area()
        {
            double a = 0;
            a = largo * ancho;
            return a;
        }
        private double largo, ancho;
    }
}
