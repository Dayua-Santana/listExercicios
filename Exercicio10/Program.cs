using System;
using System.Numerics;
class Progam
{
    static void Main(string[] args)
    {
        Console.WriteLine("Quantos pães você vendeu: ");
        int qtdPaes = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Quantas broas você vendeu: ");
        int qtdBroas = Convert.ToInt32(Console.ReadLine());

        double total = CalcularTotal(qtdPaes, qtdBroas);
        double poupanca = total * 0.10;

        Console.WriteLine("\n---  RESULTADOS ---");
        Console.WriteLine($"Total arrecadado: R$ {total:F2}");
        Console.WriteLine($"Valor a guardar na poupança (10%): R$ {poupanca:F2}");


    }
    static double CalcularTotal(int qtdPaes, int qtdBroas)
    {
        return (qtdPaes * 0.12) + (qtdBroas * 1.50);
    }
}