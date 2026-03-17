using System;

class Progam
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite seu Valor Fixo: ");
        double salarioBase = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite seu Valor vendido por mês: ");
        double totalVendas = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite seu Percentual de Comissão: ");
        double percentualComissao = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Press Enter para continuar......");
        Console.ReadLine();
        double comissao = Comissao(totalVendas, percentualComissao);

        Console.WriteLine($"Sua comissão é: {comissao}. e seu Salário total é: {salarioBase + comissao}");

    }
    static double Comissao(double totalVendas, double percetual)
    {
        double resultado = totalVendas * (percetual / 100);
        return resultado;
    }
}
