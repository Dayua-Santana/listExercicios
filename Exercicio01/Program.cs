//Crie um programa para calcular o volume de uma caixa retangular
//Comprimento x Largura x Altura


using System;
class Progam01
{
    static void Main(string[] args)
    {
        Console.WriteLine("---Controle Volume de Caixa---");


        Console.WriteLine("Qual o valor da Largura");
        double larg = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Qual o valor do Comprimento");
        double comp = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Qual o valor da Altura");
        double altu = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Pressione Enter para ver RESULTADO.....");
        Console.ReadLine();
        Console.WriteLine($"O volume total é: {Calcularvalor(comp, larg, altu)}");
    }


    static double Calcularvalor(double comprimento, double largura, double altura)
    {
        double volume = comprimento * largura * altura;
        return volume;
    }
}