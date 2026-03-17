using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite o valor de A: ");
        int valorA = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Digite o valor de B: ");
        int valorB = Convert.ToInt32(Console.ReadLine());

        int c;
        if (valorA == valorB)
        {
            c = valorA + valorB;
            Console.WriteLine($"Valores iguais!! a soma é {c}");
        }
        else
        {
            c = valorA * valorB;
            Console.WriteLine($"Valores diferentes! A multiplicação é: {c}");
        }

    }
}