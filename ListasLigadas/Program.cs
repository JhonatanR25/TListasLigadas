using System.Text;

namespace ListasLigadas;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Title = "Taller #5 - Listas Doblemente Ligadas";

        Console.WriteLine("==========================================");
        Console.WriteLine("     Taller #5 - Listas Doblemente Ligadas");
        Console.WriteLine("==========================================");
        Console.WriteLine();
        Console.WriteLine("Seleccione el tipo de dato para la lista:");
        Console.WriteLine("1. Números enteros");
        Console.WriteLine("2. Texto");
        Console.WriteLine();

        int tipoDato = LeerTipoDato();

        Console.Clear();

        if (tipoDato == 1)
        {
            EjecutarMenu<int>(LeerEntero);
        }
        else
        {
            EjecutarMenu<string>(LeerTexto);
        }
    }

    private static void EjecutarMenu<T>(Func<string, T> leerDato) where T : IComparable<T>
    {
        ListaDoble<T> lista = new ListaDoble<T>();
        int opcion;

        do
        {
            MostrarMenu();
            opcion = LeerOpcion();

            Console.WriteLine();

            switch (opcion)
            {
                case 1:
                    T datoAdicionar = leerDato("Ingrese el dato a adicionar: ");
                    lista.Adicionar(datoAdicionar);
                    Console.WriteLine("Dato adicionado correctamente en orden ascendente.");
                    break;

                case 2:
                    lista.MostrarAdelante();
                    break;

                case 3:
                    lista.MostrarAtras();
                    break;

                case 4:
                    lista.OrdenarDescendentemente();
                    break;

                case 5:
                    lista.MostrarModas();
                    break;

                case 6:
                    lista.MostrarGrafico();
                    break;

                case 7:
                    T datoBuscar = leerDato("Ingrese el dato que desea buscar: ");

                    if (lista.Existe(datoBuscar))
                    {
                        Console.WriteLine($"El dato {datoBuscar} sí existe en la lista.");
                    }
                    else
                    {
                        Console.WriteLine($"El dato {datoBuscar} no existe en la lista.");
                    }

                    break;

                case 8:
                    T datoEliminarUno = leerDato("Ingrese el dato del cual desea eliminar una ocurrencia: ");

                    if (lista.EliminarUnaOcurrencia(datoEliminarUno))
                    {
                        Console.WriteLine($"Se eliminó una ocurrencia de {datoEliminarUno}.");
                    }
                    else
                    {
                        Console.WriteLine($"No se encontró el dato {datoEliminarUno} en la lista.");
                    }

                    break;

                case 9:
                    T datoEliminarTodos = leerDato("Ingrese el dato del cual desea eliminar todas las ocurrencias: ");
                    int eliminados = lista.EliminarTodasLasOcurrencias(datoEliminarTodos);

                    if (eliminados > 0)
                    {
                        Console.WriteLine($"Se eliminaron {eliminados} ocurrencia(s) de {datoEliminarTodos}.");
                    }
                    else
                    {
                        Console.WriteLine($"No se encontró el dato {datoEliminarTodos} en la lista.");
                    }

                    break;

                case 0:
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }

            if (opcion != 0)
            {
                Pausar();
            }

        } while (opcion != 0);
    }

    private static void MostrarMenu()
    {
        Console.Clear();

        Console.WriteLine("==========================================");
        Console.WriteLine("              MENÚ PRINCIPAL");
        Console.WriteLine("==========================================");
        Console.WriteLine("1. Adicionar");
        Console.WriteLine("2. Mostrar hacia adelante");
        Console.WriteLine("3. Mostrar hacia atrás");
        Console.WriteLine("4. Ordenar descendentemente");
        Console.WriteLine("5. Mostrar la(s) moda(s)");
        Console.WriteLine("6. Mostrar gráfico");
        Console.WriteLine("7. Existe");
        Console.WriteLine("8. Eliminar una ocurrencia");
        Console.WriteLine("9. Eliminar todas las ocurrencias");
        Console.WriteLine("0. Salir");
        Console.WriteLine("==========================================");
        Console.Write("Seleccione una opción: ");
    }

    private static int LeerTipoDato()
    {
        while (true)
        {
            Console.Write("Opción: ");
            string? entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int opcion) && (opcion == 1 || opcion == 2))
            {
                return opcion;
            }

            Console.WriteLine("Debe ingresar 1 para números enteros o 2 para texto.");
        }
    }

    private static int LeerOpcion()
    {
        while (true)
        {
            string? entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int opcion) && opcion >= 0 && opcion <= 9)
            {
                return opcion;
            }

            Console.Write("Opción inválida. Ingrese una opción entre 0 y 9: ");
        }
    }

    private static int LeerEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int numero))
            {
                return numero;
            }

            Console.WriteLine("Entrada inválida. Debe ingresar un número entero.");
        }
    }

    private static string LeerTexto(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? entrada = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(entrada))
            {
                return entrada.Trim();
            }

            Console.WriteLine("Entrada inválida. El texto no puede estar vacío.");
        }
    }

    private static void Pausar()
    {
        Console.WriteLine();
        Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}