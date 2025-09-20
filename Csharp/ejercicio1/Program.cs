using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int código;
            double precio_producto, precio_total=0;
            Console.WriteLine("Estimado usuario, ingrese el \nprecio del producto: ");
            precio_producto = double.Parse(Console.ReadLine());

            Console.WriteLine("Estimado usuario, ingrese el \ncódigo del producto:");
            Console.WriteLine("[1] Estudiante\n[2]Empleado\n[3]Cliente frecuente");
            código=int.Parse(Console.ReadLine());

            switch (código)
            {
                case 1:
                    Console.WriteLine("DESCUENTO DE ESTUDIANTE\n¡Descuento del 10%!");
                    precio_total = precio_producto - (precio_producto * 0.10);
                    Console.WriteLine("El monto total a pagar es de: S./" + precio_total);
                    break;
                case 2:
                    Console.WriteLine("DESCUENTO DE EMPLEADO\n¡Descuento del 15%!");
                    precio_total = precio_producto - (precio_producto * 0.15);
                    Console.WriteLine("El monto total a pagar es de: S./ " + precio_total);
                    break;
                case 3:
                    Console.WriteLine("DESCUENTO DE EL MÁS FRECUENTE\n¡Descuento del 20% por ser cliente frecuente!");
                    precio_total = precio_producto - (precio_producto * 0.20);
                    Console.WriteLine("El monto total a pagar es de S./" + precio_total);
                    break;
                default:
                    Console.WriteLine("CÓDIGO INVÁLIDO");
                    break;
            }
            if (precio_producto > 500)
            {
                Console.WriteLine("COMPRA MAYOR A S./500");
                precio_total = precio_total - (precio_total * 0.05);
                precio_total=Math.Round(precio_total, 2);
            }

            Console.WriteLine("Total: S./ "+precio_total);
            Console.WriteLine("¡Gracias por su visita!");
            Console.ReadKey();

        }
    }
}
