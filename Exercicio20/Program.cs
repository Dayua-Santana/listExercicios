using System;
class Progam
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite um valor para N (1 a 10): ");
        int n = Convert.ToInt32(Console.ReadLine());

        if (n >= 1 && n <= 10)
        {
            Console.WriteLine($"\nTabuada de {n}");

            for (int i = 0; i <= 10; i++)
            {
                int resultado = i * n;

                Console.WriteLine($"{i} x {n} = {resultado}");
            }
        }
        else
        {
            Console.WriteLine("Por favor, digite um número entre 1 e 10.");
        }
    }
}
