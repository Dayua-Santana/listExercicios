// Escreva um algoritmo que leia três valores inteiros e diferentes e mostre-os em ordem decrescente.


using System;

class Progam
{
    static void Main(string[] args)
    {
        int[] numeros = new int[3];

        Console.WriteLine("Digite 3 números diferentes: ");
        for (int i = 0; i < 3; i++)
        {
            Console.Write($"Número {i + 1}: ");
            numeros[i] = Convert.ToInt32(Console.ReadLine());
        }

        // 2. Ordenamos (ele coloca do menor para o maior por padrão)
        Array.Sort(numeros);
        // 3. Invertemos para ficar decrescente (maior para o menor)
        Array.Reverse(numeros);

        Console.WriteLine("\nOrdem Decrescente: ");
        foreach (int n in numeros)
        {
            Console.WriteLine(n);
        }

    }
}