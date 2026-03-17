using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite um número inteiro: ");
        int numero = Convert.ToInt32(Console.ReadLine());

        if (Ehpar(numero))
        {
            Console.WriteLine($"O número {numero} é PAR");
        }
        else
        {
            Console.WriteLine($"O número {numero} é IMPAR");
        }

    }

    static bool Ehpar(int n)
    {
        return n % 2 == 0;
    }
}