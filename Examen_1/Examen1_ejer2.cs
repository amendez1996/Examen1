using System;

class Program
{

    static void Main()
    {
        string[] catalogo = { "A", "B", "C", "D", "E" };
        double[] precios = { 10.0, 15.0, 20.0, 25.0, 30.0 };
        int[,] registros = new int[50, 3];
        int contador = 0;

        int opcion = 0;

        do
        {
            Console.WriteLine("\n1.Registrar evento");
            Console.WriteLine("2.Mostrar registros");
            Console.WriteLine("3.Calcular total");
            Console.WriteLine("4.Salir");
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1: RegistrarEvento(registros, catalogo, precios, ref contador); break;
                case 2: MostrarRegistros(registros, catalogo, contador); break;
                case 3: CalcularTotal(registros, precios, contador); break;
            }

        } while (opcion != 4);

    }

    static void RegistrarEvento(int[,] matriz, string[] catalogo, double[] precios, ref int contador)
    {
        string codigo;
        int pos;

        //ciclo do-while para validar el codigo ingresado
        do
        {
            Console.WriteLine("Ingrese codigo (A, B, C, D, E:");
            codigo = Console.ReadLine();

            pos = -1;
            for (int i = 0; i < catalogo.Length; i++)
            {
                if (catalogo[i] == codigo)
                {
                    pos = i;
                    break;
                }
            }

            if (pos == -1)
                Console.WriteLine("Código no encontrado, intente nuevamente.");

        } while (pos == -1); //hasta que el codigo sea sea el correcto

        //cuando el codigo es corecto, se pide la cantidad
        Console.Write("Cantidad: ");
        double cantidad = Convert.ToDouble(Console.ReadLine());
        matriz[contador, 0] = pos;
        matriz[contador, 1] = (int)cantidad; //la cantidad en numero entero
        matriz[contador, 2] = 1;
        contador++;
    }

    static void MostrarRegistros(int[,] matriz, string[] catalogo, int contador)
    {
        for (int i = 0; i < contador; i++)
        {
            Console.WriteLine("Item: " + catalogo[matriz[i, 0]] + " | Cantidad: " + matriz[i, 1]);
        }
    }

    static void CalcularTotal(int[,] matriz, double[] precios, int contador) //calculartotal calcula el total de cada registro y el total general
    {
        double totalGeneral = 0;

        for (int i = 0; i < contador; i++)
        {
            int pos = matriz[i, 0]; //indice en vector de precios
            int cantidad = matriz[i, 1];
            double total = precios[pos] * cantidad; //se mezclan la matriz-vector
            totalGeneral += total;
            Console.WriteLine("Registro " + (i + 1) + ": " + cantidad + " x " + precios[pos] + " = " + total);
        }

        Console.WriteLine("Total general: " + totalGeneral);
    }

}

