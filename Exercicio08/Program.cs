using System;
class Progam
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite um número inteiro: ");
        int numeroDigitado = Convert.ToInt32(Console.ReadLine());


        if (EhPrimo(numeroDigitado))
        {
            Console.WriteLine($"{numeroDigitado} é um número primo!!!!");
        }
        else
        {
            Console.WriteLine($"{numeroDigitado} não é um número primo!");
        }
    }

    static bool EhPrimo(int numero)
    {
        if (numero < 2)
        {
            return false;
        }

        for (int i = 2; i < numero; i++)
        {
            if (numero % i == 0)
            {
                return false;
            }
        }
        return true;

    }
}