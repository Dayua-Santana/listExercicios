// Crie um programa que calcule o consumo de combustível por quilômetro percorrido em uma viagem. O
// programa deve solicitar ao usuário:
// - A quilometragem inicial do veículo no início da viagem.
// - A quilometragem final ao término da viagem.
// - A quantidade de combustível consumida durante a viagem (em litros).

using System;

class Progam03
{
    static void Main(string[] args)
    {
        Console.WriteLine("Kilometragem inicial:  ");
        double kmInicial = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Kilometragem Final: ");
        double kmFinal = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Litros consumidos: ");
        double Combustivel = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Press Enter para vê resultado....");
        Console.ReadLine();

        Console.WriteLine($"Durante a sua viagem você consumiu {LitrosConsumidos(kmInicial, kmFinal, Combustivel)} litros de gasolina!!!");
    }


    static double LitrosConsumidos(double kmInicial, double kmFinal, double Combustivel)
    {
        double combustível = kmFinal - kmInicial / Combustivel;
        return combustível;
    }
}