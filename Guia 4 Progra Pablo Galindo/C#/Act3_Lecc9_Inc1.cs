internal class Program
{
    private static void Main(string[] args)
    {
        Console.Write("Ingresa un número entero: ");
        int numeroUsuario = int.Parse(Console.ReadLine());

        int inicio = Math.Min(20, numeroUsuario);
        int fin = Math.Max(20, numeroUsuario);

        for (int i = inicio; i <= fin; i++)
        {

            if (i % 2 != 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}