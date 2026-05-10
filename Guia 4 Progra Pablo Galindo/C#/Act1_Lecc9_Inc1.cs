internal class Program
{
    private static void Main(string[] args)
    {
        double pesoAcumulado = 0;
        double pesoManzana = 0;
        const double META = 1000;

        while (pesoAcumulado < META)
        {
            Console.WriteLine("Faltan {0}g para el kilo", META - pesoAcumulado);
            Console.WriteLine("Ingrese peso de la manzana (100-300g): ");

            String entrada = Console.ReadLine();
            if (double.TryParse(entrada, out pesoManzana))
            {
                if (pesoManzana >= 100 && pesoManzana <= 300)
                {
                    pesoAcumulado += pesoManzana;
                    Console.WriteLine("Agregada. Total: {0}g", pesoAcumulado);
                }
                else
                {
                    Console.WriteLine("ERROR: La manzana no cumple con el peso");
                }
            }
            else
            {
                Console.WriteLine("Entrada es invalidaa, ingrese solo numeros");
            }
        }
        Console.WriteLine("\n-------------------");
        Console.WriteLine("¡Ya tiene el kilo de manzana! total {0}g ", pesoAcumulado);
        Console.WriteLine("--------------------\n");

        Console.WriteLine("Presione cualquier tecla para salir...");
        Console.ReadKey();
    }
}