using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a,b ,c ;

            Console.WriteLine("Ingrese el primer numero");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo numero");
            b = int.Parse(Console.ReadLine());  
            Console.WriteLine("Ingrese el tercer numero");
            c = int.Parse(Console.ReadLine());

            if (a >= b && a >= c)
                Console.WriteLine("El mayor es A");

            else if (b >= a && b >= c)
                Console.WriteLine("El mayor es B");

            else
                Console.WriteLine("El mayor es C"); 


        }
    }
}
