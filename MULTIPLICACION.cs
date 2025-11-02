using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICAS_C_
{
    internal class MULTIPLICACION
    {
        int num1, num2, multiplicacion;
        public void multiplicar()
        {
            Console.WriteLine("Ingrese el primer numero:");
            num1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo numero:");
            num2 = int.Parse(Console.ReadLine());
            multiplicacion = num1 * num2;
            Console.WriteLine("La multiplicacion de los dos numeros es: " + multiplicacion);
            Console.ReadKey();
        }
    }
}
