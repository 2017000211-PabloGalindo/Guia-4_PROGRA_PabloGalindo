internal class Program
{
    private static void Main(string[] args)
    {
        int suma = 0;

        for (int i = 1; i <= 50; i++)
        {
            bool esprimo = true;

            if (i <= 1)
            {
                esprimo = false;
            }
            else
            {
                for (int j = 2; j < i; j++)
                {
                    if (i % j == 0)
                    {
                        esprimo = false;
                        break;
                    }
                }
            }

            if (esprimo)
            {
                suma += i;
            }
        }

        Console.WriteLine("La suma de los números primos es de: " + suma);
    }
}