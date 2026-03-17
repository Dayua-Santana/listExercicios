using System;
class Progam
{
    static void Main(string[] args)
    {
        Console.Write("Digite um valor para calcular o fatorial: ");
        int a = Convert.ToInt32(Console.ReadLine());

        if (a < 0)
        {
            Console.WriteLine("Não existe fatorial de número negativo.");
        }
        else
        {
            long resultado = 1;
            Console.Write($"{a}! =");

            for (int i = a; i >= 1; i--)
            {
                resultado *= i;

                if (i > 1)
                {
                    Console.Write($"{i} X");
                }
                else
                {
                    Console.Write($"{i} =");
                }
            }
            Console.WriteLine(resultado);
        }
    }
}