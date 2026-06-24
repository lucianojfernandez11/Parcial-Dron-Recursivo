using System;
using PARCIALDRON; 

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== SISTEMA DE SIMULACIÓN DE DRON ===");

        // 1. Entrada de datos validada
        int N = 0;
        while (N <= 0)
        {
            Console.Write("Ingrese el tamaño del terreno (N): ");
            if (!int.TryParse(Console.ReadLine(), out N) || N <= 0)
                Console.WriteLine("Entrada inválida. Ingrese un número mayor a 0.");
        }

        int x = -1;
        while (x < 0 || x >= N)
        {
            Console.Write($"Ingrese fila inicial (X) (entre 0 y {N - 1}): ");
            if (!int.TryParse(Console.ReadLine(), out x) || x < 0 || x >= N)
                Console.WriteLine($"El valor debe estar entre 0 y {N - 1}.");
        }

        int y = -1;
        while (y < 0 || y >= N)
        {
            Console.Write($"Ingrese columna inicial (Y) (entre 0 y {N - 1}): ");
            if (!int.TryParse(Console.ReadLine(), out y) || y < 0 || y >= N)
                Console.WriteLine($"El valor debe estar entre 0 y {N - 1}.");
        }

        // 2. Ejecución de la simulación
        SimuladorDron dron = new SimuladorDron(N);

        Console.WriteLine("Calculando ruta...");
        if (dron.ResolverDron(x, y, 1))
        {
            Console.WriteLine("¡Ruta encontrada con éxito!");
            dron.MostrarMatriz();

           
            Console.WriteLine("Simulación procesada y lista para persistir.");
        }
        else
        {
            Console.WriteLine("Lo sentimos, no se encontró una ruta posible para esas coordenadas.");
        }
    }
}