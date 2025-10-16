using ControleAnaliseTransacoesPOO2.Models;
using System;

class Program
{
    static void Main()
    {
        decimal limite = decimal.Parse(Console.ReadLine());
        //decimal limite = decimal.TryParse(Console.ReadLine(), out var tempLimite) ? tempLimite : 0;   
        int quantidade = int.Parse(Console.ReadLine());

        var analisador = new AnalisadorDeTransacoes(limite);

        for (int i = 0; i < quantidade; i++)
        {
            decimal valor = decimal.Parse(Console.ReadLine());
            
            analisador.AdicionarTransacao(valor);
        }

        analisador.ExibirRelatorio();
    }
}
