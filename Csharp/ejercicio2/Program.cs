using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Calificación=0;

            Console.WriteLine("Usuario, ingrese la calificación");
            Calificación= Convert.ToInt32(Console.ReadLine());

            if (Calificación >= 0 & Calificación <= 20)
            {
                Console.WriteLine("Dentro del rango");


                switch (Calificación)
                {
                    //usar "when" cuando entra, en este caso, 
                    //solo si se cumple esta condición extra :3
                    case int n when n <= 10:
                        Console.WriteLine("Desaprobado");
                        break;
                    case int n when n >= 11 && n <= 13:
                        Console.WriteLine("Regular");
                        break;
                    case int n when n >= 14 && n <= 17:
                        Console.WriteLine("Bueno");
                        break;
                    case int n when n >= 18 && n <= 20:
                        Console.WriteLine("Excelente");
                        break;
                }

                if (Calificación >= 14 & Calificación % 2 == 0)
                {
                    Console.WriteLine("¡Súper! Buen desempeño.");
                }
                else
                {
                    Console.WriteLine("Necesita reforzar.");
                }

                double raíz = Math.Round(Math.Sqrt(Calificación), 2);
                double potencia_cúbica = Math.Pow(Calificación, 3);

                Console.WriteLine("Raíz cuadrada: " + raíz);
                Console.WriteLine("Potencia cúbica: " + potencia_cúbica);
            }
            else
            {
                Console.WriteLine("Fuera del rango");
            }
            Console.ReadKey();
        }
    }
}
