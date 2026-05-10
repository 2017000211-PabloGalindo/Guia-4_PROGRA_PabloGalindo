internal class Program
{
    private static void Main(string[] args)
    {
        int contadorPrimos = 0;
        int sumaPrimos = 0;

        for (int i = 1; i <= 100; i++)
        {
            int divisores = 0;
            for (int j = 1; j <= i; j++)
            {
                if (i % j == 0) divisores++;
            }

            if (divisores == 2)
            {
                contadorPrimos++;
                sumaPrimos += i;
            }
        }

        Console.WriteLine($"Cantidad de números primos: {contadorPrimos}");
        Console.WriteLine($"Suma total de números primos: {sumaPrimos}");
    }
}