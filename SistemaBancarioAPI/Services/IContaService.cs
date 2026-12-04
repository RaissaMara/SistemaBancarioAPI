using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Services
{
    public interface IContaService
    {
        //Depositar
        public async Task Depositar(int contaId, decimal valor)
        {
            conta.Saldo += valor;

           //Sacar
           if(conta.Saldo<valor)
           {
                throw new Exception("Saldo insuficiente");
           }

            //Aplicar taxa para Conta Corrente
            if (conta.TipoConta == "Corrente")
            {
                valor += 5;
            }
        }

    }
}
