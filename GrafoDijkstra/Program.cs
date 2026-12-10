using System;

class Program
{
    static void Main()
    {
        Grafo grafo = new Grafo();

        int opcion, origen, destino;

        do
        { 
            Console.WriteLine("\n=== GRAFO Y DIJKSTRA por Yamil Castro y Gabriel Avalos ===");
            Console.WriteLine("1. Mostrar grafo");
            Console.WriteLine("2. Buscar camino mas corto");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Opción inválida.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    grafo.MostrarGrafo();
                    break;
                case 2:
                    grafo.MostrarCiudades();

                    Console.WriteLine("Ciudad de origen:");
                    if (!int.TryParse(Console.ReadLine(), out origen))
                    {
                        Console.WriteLine("Origen inválido.");
                        break;
                    }

                    Console.WriteLine("Ciudad de destino: ");
                    if (!int.TryParse(Console.ReadLine(), out destino))
                    {
                        Console.WriteLine("Destino inválido.");
                        break;
                    }

                    if (origen >= 0 && origen < 5 && destino >= 0 && destino < 5)
                    {
                        grafo.Dijkstra(origen, destino);
                    }
                    else
                    {
                        Console.WriteLine("Seleccione una opción válida.");
                    }
                    break;
            }
        } while (opcion != 3);
    }
}