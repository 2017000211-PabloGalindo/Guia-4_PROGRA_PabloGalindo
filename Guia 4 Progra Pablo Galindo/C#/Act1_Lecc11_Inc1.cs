internal class Program
{
    private static void Main(string[] args)
    {
        int capacidadTotal = 200;
        int autosIngresados = 0;

        Console.WriteLine("===ESTACIONAMIENTO===");

        do
        {
            int disponibles = capacidadTotal - autosIngresados;

            Console.WriteLine($"Cajones disponibles: {disponibles}");
            Console.WriteLine("Presione [Enter] para registrar la entrada de un auto...");
            Console.ReadLine(); 

            autosIngresados++;

        } while (autosIngresados < capacidadTotal);

        
        Console.WriteLine("\n-------------------------------------------");
        Console.WriteLine("¡¡¡Ya no hay cajones libres!!!");
        Console.WriteLine("-------------------------------------------");
    }
}

