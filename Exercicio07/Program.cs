//7. Crie um programa para calcular a média ponderada de duas provas realizadas por um aluno

using System;
using System.Runtime.InteropServices.Marshalling;
class Progam
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite a primeira nota: ");
        double nota1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite peso da primeira nota: ");
        double peso1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite a segunda nota: ");
        double nota2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite peso da segunda nota: ");
        double peso2 = Convert.ToDouble(Console.ReadLine());


        Console.WriteLine("Press Enter para obter Resultado......");
        Console.ReadLine();

        Console.WriteLine($"a média ponderada de duas provas realizadas por um aluno é {Calcular(nota1, peso1, nota2, peso2):F2}");
    }

    static double Calcular(double nota1, double peso1, double nota2, double peso2)
    {
        double resultado = ((nota1 * peso1) + (nota2 * peso2)) / (peso1 + peso2);

        return resultado;
    }


}