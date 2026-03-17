using System;

class Progam
{
    static void Main(string[] args)
    {
        Console.WriteLine("Me informe a primeira nota do aluno: ");
        double nota1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Me informe a segunda nota do aluno: ");
        double nota2 = Convert.ToDouble(Console.ReadLine());

        // CORRIGIDO: Agora enviamos nota1 e nota2 para o método
        Console.WriteLine($"A média harmônica da nota do aluno é {Verificando(nota1, nota2):F2}");
    }

    static double Verificando(double nota1, double nota2)
    {
        double resultado = 0;
        double denominador;

        if (nota1 > 0 && nota2 > 0)
        {
            // CORRIGIDO: Usamos 1.0 para garantir que o resultado tenha decimais
            denominador = (1.0 / nota1) + (1.0 / nota2);
            resultado = 2 / denominador;
        }
        else
        {
            Console.WriteLine("\n[AVISO] Digite apenas notas maiores que zero!");
        }

        return resultado;
    }
}