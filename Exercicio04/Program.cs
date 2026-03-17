//Crie um programa para converter a temperatura da escala Celsius para a escala Fahrenheit

using System;
class Progam
{
    static void Main(string[] args)
    {

        Console.WriteLine("------------------------------------------------");
        Console.WriteLine("---Conversor Celsius para escala Fahrenheit---");
        Console.WriteLine("------------------------------------------------");


        Console.WriteLine("É quantos graus celsius: ");
        double grauCelsius = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Press enter para continuar........");
        Console.ReadLine();
        Console.WriteLine($"O seu {grauCelsius} Graus Celsius, em escala Fahrenheit é: {Conversor(grauCelsius)}");
    }

    static double Conversor(double celsius)
    {
        double f = (celsius * 1.8) + 32;
        return f;
    }
}