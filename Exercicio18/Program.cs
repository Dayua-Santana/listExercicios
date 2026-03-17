using System;

class Progam
{
    static void Main(string[] args)
    {

        for (int i = 101; i < 200; i += 2)
        {
            Console.WriteLine($"Números impares entre 100 e 200: {i}");
        }

        Console.WriteLine("\nFim da lista. Pressione qualquer tecla para sair.");
        Console.ReadKey();
    }
}
