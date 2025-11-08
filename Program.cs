using System;
using System.Collections.Generic;

namespace ExamenFinal
{
    class Program
    {
        private static Dictionary<int, long> memo = new Dictionary<int, long>();

        static void Main()
        {
            Console.WriteLine("Examen Final - 008 Algoritmos");
            Console.WriteLine("UMG 2025");

            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\nBienvenido al sistema. Seleccione una opción:");
                Console.WriteLine("1. Mostrar nombre completo");
                Console.WriteLine("2. Mostrar carnet");
                Console.WriteLine("3. Mostrar DPI");
                Console.WriteLine("4. Mostrar fecha de nacimiento");
                Console.WriteLine("5. Calcular número de Fibonacci");
                Console.WriteLine("6. Salir");

                Console.Write("Opción: ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine("Nombre completo: Yulian Pérez Suriano");
                        break;
                    case "2":
                        Console.WriteLine("Carnet: 1790-25-16650");
                        break;
                    case "3":
                        Console.WriteLine("DPI: 3097 16780 0611");
                        break;
                    case "4":
                        Console.WriteLine("Fecha de nacimiento: 25/10/2006");
                        break;
                    case "5":
                        CalcularFibonacci();
                        break;
                    case "6":
                        salir = true;
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Por favor, selecciona una opción válida.");
                        break;
                }
            }
        }

        static void CalcularFibonacci()
        {
            Console.Write("Introduce un número para calcular su valor en la serie de Fibonacci: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num >= 0)
            {
                long resultado = Fibonacci(num);
                Console.WriteLine($"El número de Fibonacci en la posición {num} es: {resultado}");
            }
            else
            {
                Console.WriteLine("Por favor, ingrese un número entero positivo.");
            }
        }

        static long Fibonacci(int n)
        {
            if (memo.ContainsKey(n))
                return memo[n];

            long resultado;
            if (n <= 1)
                resultado = n;
            else
                resultado = Fibonacci(n - 1) + Fibonacci(n - 2);

            memo[n] = resultado;
            return resultado;
        }
    }
}
