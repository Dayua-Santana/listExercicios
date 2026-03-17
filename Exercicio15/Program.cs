using System;
using System.Globalization;

class Progam
{
    static void Main(string[] args)
    {
        Console.WriteLine("Qual o seu peso: ");
        double peso = Convert.ToDouble(Console.ReadLine());

        Console.Write("Qual sua altura: ");
        double altura = Convert.ToDouble(Console.ReadLine());
        double calculoIMC = IMC(peso, altura);
        if (calculoIMC < 18.5)
        {
            Console.WriteLine($"Se IMC é {calculoIMC:F1}. está abaixo do peso!");
        }
        else if (calculoIMC < 25)
        {
            Console.WriteLine($"Se IMC é {calculoIMC:F1}. seu peso está normal. :)");
        }
        else if (calculoIMC < 30)
        {
            Console.WriteLine($"Se IMC é {calculoIMC:F1}. está acima do peso.");
        }
        else
        {
            Console.WriteLine($"Se IMC é {calculoIMC:F1}. está obeso.");
        }
    }

    static double IMC(double peso, double altura)
    {
        return peso / (altura * altura);
    }

}
