using System;
namespace Figuras
{
    abstract class Figura3D
    {
        public abstract void Descripcion();
        public abstract double CalculoVolumen();
    }
    class Esfera : Figura3D
    {
        private double radio;
        public Esfera(double radio)
        {
            this.radio = radio;
        }
        public override void Descripcion()
        {
            Console.WriteLine("La esfera es un sólido perfectamente redondo en tres dimensiones.");
        }
        public override double CalculoVolumen()
        {
            return (4.0 / 3.0) * 3.1416 * Math.Pow(radio, 3);
        }
    }
    class Cono : Figura3D
    {
        private double radio;
        private double altura;
        public Cono(double radio, double altura)
        {
            this.radio = radio;
            this.altura = altura;
        }
        public override void Descripcion()
        {
            Console.WriteLine("El cono es un sólido con base circular y una superficie lateral que converge en un vértice.");
        }
        public override double CalculoVolumen()
        {
            return (1.0 / 3.0) * 3.1416 * Math.Pow(radio, 2) * altura;
        }
    }
    class PrismaHexagonal : Figura3D
    {
        private double lado;
        private double apotema;
        private double altura;
        public PrismaHexagonal(double lado, double apotema, double altura)
        {
            this.lado = lado;
            this.apotema = apotema;
            this.altura = altura;
        }
        public override void Descripcion()
        {
            Console.WriteLine("El prisma hexagonal es un poliedro formado por dos bases hexagonales paralelas unidas por caras rectangulares.");
        }
        public override double CalculoVolumen()
        {
            return 3 * lado * apotema * altura;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            {
                Console.Clear();
                Console.WriteLine("=== MENÚ DE FIGURAS 3D ===");
                Console.WriteLine("1. Esfera");
                Console.WriteLine("2. Cono");
                Console.WriteLine("3. Prisma Hexagonal");
                Console.Write("Seleccione una opción: ");
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }
                Figura3D figura = null;
                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el radio de la esfera: ");
                        double radioEsfera = Convert.ToDouble(Console.ReadLine());
                        figura = new Esfera(radioEsfera);
                        break;
                    case 2:
                        Console.Write("Ingrese el radio del cono: ");
                        double radioCono = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Ingrese la altura del cono: ");
                        double alturaCono = Convert.ToDouble(Console.ReadLine());
                        figura = new Cono(radioCono, alturaCono);
                        break;
                    case 3:
                        Console.Write("Ingrese el lado del prisma hexagonal: ");
                        double lado = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Ingrese la apotema del prisma hexagonal: ");
                        double apotema = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Ingrese la altura del prisma hexagonal: ");
                        double altura = Convert.ToDouble(Console.ReadLine());
                        figura = new PrismaHexagonal(lado, apotema, altura);
                        break;
                }
                if (figura != null)
                {
                    Console.Clear();
                    figura.Descripcion();
                    Console.WriteLine($"El volumen es: {figura.CalculoVolumen():F2}\n");
                    Console.WriteLine("Presione una tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }
    }
}
