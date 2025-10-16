using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ControleAnaliseTransacoesPOO2.Models
{
    public class AnalisadorDeTransacoes
    {
        public decimal Limite { get; set; }
        public List<decimal> Transacoes { get; }

        public AnalisadorDeTransacoes(decimal limite)
        {
            Limite = limite;
            Transacoes = new List<decimal>();
        }

        public void AdicionarTransacao(decimal valor)
        {
            Transacoes.Add(valor);
        }

        public List<decimal> ObterTransacoesSuspeitas()
        {
            return Transacoes.Where(t => t > Limite).ToList();
        }

        public void ExibirRelatorio()
        {
            var suspeitas = ObterTransacoesSuspeitas();

            if (suspeitas.Count == 0)
            {
                Console.WriteLine("Nenhuma transacao suspeita encontrada.");
                return;
            }

            else
            {
                decimal totalSuspeitas = suspeitas.Sum();
                int numeroSuspeitas = suspeitas.Count();

                string transacaoTexto = numeroSuspeitas == 1 ? "transacao suspeita" : "transacoes suspeitas";

                Console.WriteLine($"Transacoes suspeitas: {totalSuspeitas:F2} \n {numeroSuspeitas} {transacaoTexto}");
            }
        }
    }
}