using System;
class Progam02
{
    static void Main()
    {
        Console.WriteLine("Digite o Raio do cilindro: ");
        double raio = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite a altura do Cilindro: ");
        double altura = Convert.ToDouble(Console.ReadLine());

        double volume = Math.PI * Math.Pow(raio, 2) * altura;

        Console.WriteLine($"O volume do cilindro é : {volume:F2}");
    }
}