using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    // ------------------ VARIABLES GLOBALES ------------------
    static Queue<int> buffer = new Queue<int>();   // Almacén temporal
    static int bufferSize = 5;                     // Capacidad máxima

    static SemaphoreSlim empty = new SemaphoreSlim(5); // Lugares vacíos
    static SemaphoreSlim full = new SemaphoreSlim(0);  // Lugares llenos
    static object lockObject = new object();            // Exclusión mutua

    static void Main()
    {
        Console.Title = "Simulador de Sistemas Operativos";
        MostrarMenuPrincipal();
    }

    // ------------------ MENÚ PRINCIPAL ------------------
    static void MostrarMenuPrincipal()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("==========================================");
        Console.WriteLine("     SIMULADOR DE SISTEMAS OPERATIVOS");
        Console.WriteLine("==========================================");
        Console.ResetColor();
        Console.WriteLine("Seleccione una opción:\n");
        Console.WriteLine("1. Process Synchronization");
        Console.WriteLine("0. Salir");

        Console.Write("\nOpción: ");
        string opcion = Console.ReadLine();

        if (opcion == "1")
        {
            MostrarMenuSincronizacion();
        }
        else if (opcion == "0")
        {
            Console.WriteLine("Saliendo del simulador...");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Opción inválida. Intente de nuevo.\n");
            Console.ResetColor();
            MostrarMenuPrincipal();
        }
    }

    // ------------------ MENÚ DE SINCRONIZACIÓN ------------------
    static void MostrarMenuSincronizacion()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n--- Process Synchronization ---");
        Console.ResetColor();
        Console.WriteLine("Seleccione un problema:\n");
        Console.WriteLine("1. Productor - Consumidor");
        Console.WriteLine("0. Volver");

        Console.Write("\nOpción: ");
        string opcion = Console.ReadLine();

        if (opcion == "1")
        {
            EjecutarProductorConsumidor();
        }
        else if (opcion == "0")
        {
            Console.Clear();
            MostrarMenuPrincipal();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Opción inválida. Intente de nuevo.\n");
            Console.ResetColor();
            MostrarMenuSincronizacion();
        }
    }

    // ------------------ EJECUTAR PRODUCTOR-CONSUMIDOR ------------------
    static void EjecutarProductorConsumidor()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Iniciando simulación: Productor - Consumidor\n");
        Console.ResetColor();

        Thread productor = new Thread(Productor);
        Thread consumidor = new Thread(Consumidor);

        productor.Start();
        consumidor.Start();

        productor.Join();
        consumidor.Join();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n✅ Simulación terminada correctamente.");
        Console.ResetColor();

        Console.WriteLine("\nPresione una tecla para volver al menú...");
        Console.ReadKey();
        Console.Clear();
        MostrarMenuPrincipal();
    }

    // ------------------ MÉTODO PRODUCTOR ------------------
    static void Productor()
    {
        Random random = new Random();
        for (int i = 1; i <= 10; i++)
        {
            int item = random.Next(100);

            empty.Wait(); // Espera espacio disponible
            lock (lockObject) // Exclusión mutua
            {
                buffer.Enqueue(item);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"[Productor] Produjo: {item} | Buffer: {buffer.Count}/{bufferSize}");
                Console.ResetColor();
            }
            full.Release(); // Hay un elemento más disponible
            Thread.Sleep(500);
        }
    }

    // ------------------ MÉTODO CONSUMIDOR ------------------
    static void Consumidor()
    {
        for (int i = 1; i <= 10; i++)
        {
            full.Wait(); // Espera que haya datos
            int item;
            lock (lockObject) // Exclusión mutua
            {
                item = buffer.Dequeue();
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"\t[Consumidor] Consumió: {item} | Buffer: {buffer.Count}/{bufferSize}");
                Console.ResetColor();
            }
            empty.Release(); // Hay un espacio más libre
            Thread.Sleep(800);
        }
    }
}

