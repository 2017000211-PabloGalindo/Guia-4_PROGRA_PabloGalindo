internal class Program
{
    private static void Main(string[] args)
    {
        int suma = 0;
        int numero;

        Console.WriteLine("===SUMAR NUMEROS===");
        Console.WriteLine("Ingresa números para sumar: (9 para salir)");

        do
        {
            Console.Write("Ingresa un número: ");
            numero = int.Parse(Console.ReadLine());

            if (numero != 9)
            {
                suma += numero;
            }

        } while (numero != 9);

        Console.WriteLine("\n******************************************");
        Console.WriteLine($"Suma total de los números ingresados es: {suma}");
        Console.WriteLine("*******************************************");
    }
}