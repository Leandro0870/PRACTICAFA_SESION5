using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRACTICA_S5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ejer2();
            Console.ReadKey();
        }
        static void ejer1()
        {
            double precio;
            int usuario;

            Console.WriteLine("Ingrese el precio del producto");
            precio = double.Parse(Console.ReadLine());
            Console.WriteLine("digita tu perfil para tu descuento: ");
            Console.WriteLine("1.Estudiante\n2.Empleado\n3.Cliente Frecuente ");
            usuario = int.Parse(Console.ReadLine());
            double descuento = 0;

            if (usuario == 1)
            {
                descuento = precio * 0.10;
            }
            else if (usuario == 2)
            {
                descuento = precio * 0.15;
            }
            else if (usuario == 3)
            {
                descuento = precio * 0.20;
            }
            else
            {
                Console.WriteLine("No se aplica descuento: ");
            }
            double preciofinal = precio - descuento;

            if (precio > 500)
            {
                preciofinal = preciofinal - (preciofinal * 0.05);

            }

            Console.WriteLine($"El precio final del producto es: {preciofinal:F2}");
        }
        static void ejer2()
        {
            int nota;
            Console.WriteLine("Ingrese una nota (0-20)");
            nota = int.Parse(Console.ReadLine());
            if (nota >= 0 && nota <= 20)
            {
                switch (nota)
                {
                    //Profesor, aqui tuve que declarar una nueva variable tambien en entero por lo que el switch esta dentro del condicional doble y salia en rojo y añadi el "when", "n" ahora seria quien guardara el valor que digite el usuario y depende a ello arrojará el texto de salida.

                    case int n when (n >= 0 && n <= 10):
                        if (n % 2 == 0)
                        {
                            Console.WriteLine("desaprobado");
                        }
                        else
                        {
                            Console.WriteLine("desaprobado \nNecesita reforzar");
                        }

                        break;
                    case int n when (n >= 11 && n <= 13):

                        Console.WriteLine("Regular");
                        break;
                    case int n when (n >= 14 && n <= 17):
                        Console.WriteLine("Bueno.");
                        if (n % 2 == 0)
                        {
                            Console.WriteLine("\nBuen desempeño con nota par");
                        }
                        break;
                    case int n when (n >= 18 && n <= 20):
                        Console.WriteLine("Excelente");
                        break;


                }


                double raiz = Math.Sqrt(nota);
                Console.WriteLine($"La raiz cuadrada de la nota es: {raiz:F1}");
            double potencia = Math.Pow(nota,3);
            Console.WriteLine("La nota elevado al cubo es: " + potencia);
            }
            else
            {
                Console.WriteLine("Error: La nota debe estar entre 0 y 20");
            }


        }
    }
}
