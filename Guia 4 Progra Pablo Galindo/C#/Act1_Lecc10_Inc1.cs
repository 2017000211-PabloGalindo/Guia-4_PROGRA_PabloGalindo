internal class Program
{
    private static void Main(string[] args)
    {
        const int TOTAL_SELLOS = 8;

        Console.WriteLine("Bienvenido a la Barberia PRESII");

        for (int i = 1; i <= TOTAL_SELLOS; i++)
        {
            Console.WriteLine("\nSellos Actuales: {0} de {1}",i,TOTAL_SELLOS);
            Console.WriteLine("Presione cualquier tecla para registar esta visita...");
            Console.ReadKey();

            Console.WriteLine(">>Sellos #{0} registrado correctamente- ",i);
        }
        Console.WriteLine("\n**************************");
        Console.WriteLine("¡CUPONERA COMPLETADA!");
        Console.WriteLine("Pablo, te has ganado un corte de cabello GRATIS...");
        Console.WriteLine("***************************");
    }
}