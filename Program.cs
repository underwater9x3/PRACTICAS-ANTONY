using System;

namespace PRACTICAS_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=== MENÚ DE OPERACIONES ===");
                Console.WriteLine("1. Sumar");
                Console.WriteLine("2. Restar");
                Console.WriteLine("3. Multiplicar");
                Console.WriteLine("4. Dividir");
                Console.WriteLine("5. Salir");
                Console.Write("Elija una opción: ");

                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        SUMA s = new SUMA();
                        s.sumar();
                        break;

                    case 2:
                        RESTA r = new RESTA();
                        r.restar();
                        break;

                    case 3:
                        MULTIPLICACION m = new MULTIPLICACION();
                        m.multiplicar();
                        break;

                    case 4:
                        DIVISION d = new DIVISION();
                        d.dividir();
                        break;

                    case 5:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        Console.ReadKey();
                        break;
                }
            } while (opcion != 5);
        }
    }
}
