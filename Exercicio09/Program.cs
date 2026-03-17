// A imobiliária Imóbilis vende apenas terrenos retangulares. Faça um algoritmo para ler as dimensões de um
// terreno e depois exibir a área do terreno.
using System;
class Progam
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite a Largura do Terreno: ");
        double largura = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite o Comprimento do Terreno: ");
        double comprimento = Convert.ToDouble(Console.ReadLine());

        double areaTotal = largura * comprimento;

        Console.WriteLine($"A área total do terreno é: {areaTotal} m2");
    }
}