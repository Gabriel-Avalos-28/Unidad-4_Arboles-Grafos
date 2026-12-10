using Programa1_Arbol;

namespace Programa1_Arbol
{
    class Program
    {
        static void Main()
        {
            ArbolBinario arbol = new ArbolBinario();
            int opcion, numero;

            do
            {
                Console.WriteLine("===ARBOL BINARIO por Gabriel Avalos y Yamil Castro===");
                Console.WriteLine("1. Insertar");
                Console.WriteLine("2. Buscar");
                Console.WriteLine("3. Eliminar");
                Console.WriteLine("4. Recorrido Inorden");
                Console.WriteLine("5. Recorrido Preorden");
                Console.WriteLine("6. Recorrido Postorden");
                Console.WriteLine("7. Salir");
                Console.Write("Seleccione una opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opcion Invalida.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Numero a insertar: ");
                        if (int.TryParse(Console.ReadLine(), out numero))
                            arbol.Insertar(numero);
                        else
                            Console.WriteLine("Numero Invalido.");
                        break;

                    case 2:
                        Console.Write("Numero a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out numero))

                            Console.WriteLine(arbol.Buscar(numero)
                            ? "Numero encontrado."
                            : "Numero no encontrado.");

                        else
                            Console.WriteLine("Numero Invalido.");
                        break;

                    case 3:
                        Console.Write("Numero a eliminar: ");
                        if (int.TryParse(Console.ReadLine(), out numero))
                        {
                            if (arbol.Buscar(numero))
                            {
                                arbol.Eliminar(numero);
                                Console.WriteLine("Numero eliminado.");
                            }
                            else
                                Console.WriteLine("Numero no encontrado.");

                        }
                        else
                            Console.WriteLine("Numero Invalido.");
                        break;

                    case 4:
                        Console.WriteLine("Inorden: ");
                        arbol.InOrden(arbol.Raiz);
                        Console.WriteLine();
                        break;

                    case 5:
                        Console.WriteLine("Preorden: ");
                        arbol.PreOrden(arbol.Raiz);
                        Console.WriteLine();
                        break;

                    case 6:
                        Console.WriteLine("Postorden: ");
                        arbol.PostOrden(arbol.Raiz);
                        Console.WriteLine();
                        break;
                }
            }
            while (opcion != 7);
        }
    }
}