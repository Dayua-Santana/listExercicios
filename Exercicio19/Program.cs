using System;
class Progam
{
    static void Main(string[] args)
    {
        int soma = 0; //variavel acumuladora

        for (int i = 1; i <= 500; i++)
        {
            if (i % 2 != 0 && i % 3 == 0)
            {
                soma += i;
            }
        }

        Console.WriteLine("---------------------------------------------------------");
        Console.WriteLine($"A soma dos ímpares múltiplos de 3 entre 1 e 500 é {soma}");
        Console.WriteLine("---------------------------------------------------------");
    }
}