internal class Program
{
    private static void Main(string[] args)
    {
        int cantidadCien = 0;
        int sumaTotal = 0;
        int valorBillete;

        for (int i = 1; i <= 4; i++)
        {
            Console.WriteLine("Ingrese el valor del billete " + i + " ($20, $50, $100):");

            valorBillete = int.Parse(Console.ReadLine());

            if (valorBillete == 100)
            {
                cantidadCien = cantidadCien + 1;
            }

            sumaTotal = sumaTotal + valorBillete;
        }

        Console.WriteLine("Total de billetes de $100 encontrados: " + cantidadCien);
        Console.WriteLine("Monto total de dinero en el fajo: $" + sumaTotal);


    }
}