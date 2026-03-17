using System;
class Progam
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Digite valor de A: ");
            int valorA = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Digite valor de B: ");
            int valorB = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Digite valor de C: ");
            int valorC = Convert.ToInt32(Console.ReadLine());

            if (valorA + valorB < valorC)
            {
                Console.WriteLine($"A soma de {valorA} + {valorB} é menor que {valorC}.");
                break;
            }
            else
            {
                Console.WriteLine("Digite novamente!!!");
                continue;
            }
        }


    }
}