using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarea
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                int opcion = Menu();
                switch (opcion)
                {
                    case 1:
                        Iguales();
                        break;
                    case 2:
                        Tablademulti();
                        break;
                    case 3:
                        Numerospares();
                        break;
                    case 4:
                        Environment.Exit(0);
                        return; 
                    default:
                        Console.WriteLine("Opción no válida, por favor intenta de nuevo.");
                        break;
                }
            }




        }

        static int Menu()
        {
            Console.WriteLine("1)Numero mayor,menor o igual:");
            Console.WriteLine("2)Tabla de multiplicar:");
            Console.WriteLine("3)Numeros parres y su suma:");
            Console.WriteLine("4)Salir");
            int opcion = Convert.ToInt32(Console.ReadLine());
            return opcion;
        }

        static void Iguales()
        {
            Console.WriteLine("Ingresa un Numero:");
            int numero1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ingresa otro Numero:");
            int numero2 = Convert.ToInt32(Console.ReadLine());
            if (numero1 > numero2)
            {
                Console.WriteLine("El primer numero es mayor al segundo");
            }
            if (numero1 < numero2)
            {
                Console.WriteLine("El segundo numero es mayor al primero");
            }
            else
            {
                Console.WriteLine("Los dos numeros son iguales");
            }
        }

        static void Tablademulti()
        {
            Console.WriteLine("Dame la tabla de multiplicar");
            int tabla = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{i}x{tabla}={tabla * i}");
            }
        }

        static void Numerospares()
        {
            int numero = 1;
            int suma = 0;

            while (numero <= 20)
            {
                if (numero % 2 == 0)
                {
                    suma += numero;
                    Console.WriteLine($"Número par: {numero}, Suma acumulada: {suma}");
                }
                numero++;
            }
            Console.WriteLine($"Suma total de los números pares: {suma}");
        }
    }
}

