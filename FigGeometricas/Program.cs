using System;

namespace FigGeometricas
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcion=4;

            while (opcion != 0)
            {
                Console.Clear();
                Console.WriteLine("MENU");
                Console.WriteLine("=======================");
                Console.WriteLine("1. Rectangulo");
                Console.WriteLine("2. Triangulo");
                Console.WriteLine("0. Salir");
                Console.WriteLine("=======================");
                Console.Write("Elija su opcion:");
                opcion = int.Parse(Console.ReadLine());
                try
                    {
                    switch(opcion)
                        {
                        case 1:
                            Rectangulo r = new Rectangulo();
                            double largo = 0, ancho = 0;
                            Console.Write("Ingrese largo: ");
                            largo = double.Parse(Console.ReadLine());
                            Console.Write("Ingrese ancho: ");
                            ancho = double.Parse(Console.ReadLine());
                            r.Ancho = ancho;
                            r.Largo = largo;

                            Console.WriteLine("CALCULOS");
                            Console.WriteLine("=======================");
                            Console.WriteLine("Area:"+ r.area());
                            Console.WriteLine("Perimetro:" + r.perimetro());
                            Console.ReadKey();
                            break;
                        case 2:
                            Triangulo t = new Triangulo();
                            double catO = 0, catA = 0;
                            Console.Write("Ingrese Cateto opuesto: ");
                            catO = double.Parse(Console.ReadLine());
                            Console.Write("Ingrese Cateto adyacente: ");
                            catA = double.Parse(Console.ReadLine());
                            t.CatAd = catA;
                            t.CatOp = catO;

                            Console.WriteLine("CALCULOS");
                            Console.WriteLine("=======================");
                            t.mostrar();
                            Console.ReadKey();
                            break;
                    }
                    }
                catch { }
            }
        }
    }
}
