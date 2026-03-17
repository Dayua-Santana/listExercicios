using System;
class Progam
{
    static void Main(string[] args)
    {
        Console.Write("imprimir a sequência de Fibonacci até o número: ");
        int limite = Convert.ToInt32(Console.ReadLine());

        int anterior = 0;
        int atual = 1;

        Console.WriteLine("\nSequência de Fibonacci");

        Console.Write($"{anterior}");

        while (atual <= limite)
        {
            Console.Write($", {atual}");

            int proximo = anterior + atual;
            anterior = atual;
            atual = proximo;
        }

        Console.WriteLine("\n\nFim da sequência.");
    }
}