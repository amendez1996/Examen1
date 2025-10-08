using System;

class Program
{
    // vector con tipos de libros
    static string[] tipos = { "Novela", "Infantil", "Educativo", "Historia", "Ciencia Ficcion", "Auto Ayuda" };

    // matriz de prestamos: [0]=socio, [1]=libro, [2]=tipo, [3]=estado
    static string[,] prestamos = new string[30, 4];
    static int contador = 1;

    static void Main()
    {
        Menu();
    }

    // metodo del menu principal
    static void Menu()
    {
        int opcion;
        do
        {
            Console.WriteLine(" -BIBLIOTECA ASOCIACION SOLIDARISTA-");
            Console.WriteLine("1. Registrar prestamo");
            Console.WriteLine("2. Mostrar prestamos");
            Console.WriteLine("3. Cambiar estado de un prestamo");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opcion: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    RegistrarPrestamo();
                    break;
                case 2:
                    MostrarPrestamos();
                    break;
                case 3:
                    CambiarEstado();
                    break;
                case 0:
                    Console.WriteLine("Saliendo del sistema.");
                    break;
                default:
                    Console.WriteLine("Opcion no valida");
                    break;
            }

            Console.WriteLine();

        } while (opcion != 0);
    }

    // muestra los tipos de libros (vector)
    static void MostrarTipos()
    {
        Console.WriteLine("\nTipos de libro disponibles:");
        for (int i = 0; i < tipos.Length; i++)
        {
            Console.WriteLine(i + ". " + tipos[i]);
        }
    }

    // registra un nuevo prestamo en la matriz
    static void RegistrarPrestamo()
    {
        if (contador >= prestamos.GetLength(0))
        {
            Console.WriteLine("No se pueden registrar mas prestamos");
            return;
        }

        Console.WriteLine("\nRegistrar Prestamo");
        Console.Write("Nombre del socio: ");
        string socio = Console.ReadLine();

        Console.Write("Nombre del libro solicitado: ");
        string libro = Console.ReadLine();

        MostrarTipos();
        Console.Write("Seleccione el tipo de libro (numero): ");
        int tipoIndex = int.Parse(Console.ReadLine());

        if (tipoIndex < 0 || tipoIndex >= tipos.Length)
        {
            Console.WriteLine("Numero de tipo no valido");
            return;
        }

        prestamos[contador, 0] = socio;
        prestamos[contador, 1] = libro;
        prestamos[contador, 2] = tipos[tipoIndex];
        prestamos[contador, 3] = "I"; // I = activo
        contador++;

        Console.WriteLine("Prestamo registrado correctamente");
    }

    // muestra todas las filas de la matriz
    static void MostrarPrestamos()
    {
        Console.WriteLine("\nLista de Prestamos");
        if (contador == 0)
        {
            Console.WriteLine("No hay prestamos registrados");
            return;
        }

        for (int i = 1; i < contador; i++)
        {
            Console.WriteLine(i + ". Socio: " + prestamos[i, 0] + ", Libro: " + prestamos[i, 1] + ", Tipo: " + prestamos[i, 2] + ", Estado: " + prestamos[i, 3]);
        }
    }

    // cambia el estado del prestamo
    static void CambiarEstado()
    {
        MostrarPrestamos();
        if (contador == 0)
        {
            return;
        }

        Console.Write("Ingrese el numero del prestamo a modificar: ");
        int pos = int.Parse(Console.ReadLine());

        if (pos < 1 || pos >= contador)
        {
            Console.WriteLine("Numero invalido");
            return;
        }

        Console.Write("Ingrese nuevo estado (I=activo, O=cancelado, F=finalizado): ");
        string nuevoEstado = Console.ReadLine().ToUpper();

        prestamos[pos, 3] = nuevoEstado;
        Console.WriteLine("Estado actualizado correctamente");
    }
}
