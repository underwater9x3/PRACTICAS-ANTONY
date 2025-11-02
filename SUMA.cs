using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICAS_C_
{
    internal class SUMA
    {
        int num1, num2, suma;
        public void sumar()
        {
            Console.WriteLine("Ingrese el primer numero:");
            num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo numero:");
            num2 = int.Parse(Console.ReadLine());
            suma = num1 + num2;
            Console.WriteLine("La suma de los dos numeros es: " + suma);
            Console.ReadKey();
        }
    }
}
