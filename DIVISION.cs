using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICAS_C_
{
    internal class DIVISION
    {
        int num1, num2;
        double division;
        public void dividir()
        {
            Console.WriteLine("Ingrese el primer numero:");
            num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo numero:");
            num2 = int.Parse(Console.ReadLine());
            if (num2 != 0)
            {
                division = (double)num1 / num2;
                Console.WriteLine("La division de los dos numeros es: " + division);
            }
            else
            {
                Console.WriteLine("Error: No se puede dividir por cero.");
            }
            Console.ReadKey();
        }
    }
}
