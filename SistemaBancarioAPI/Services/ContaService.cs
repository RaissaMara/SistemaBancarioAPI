using SistemaBancarioAPI.Models;
using SistemaBancarioAPI.Repositories;

namespace SistemaBancarioAPI.Services
{
    public class ContaService : IContaService
    {
        private readonly IContaRepository _repository;

        public ContaService(IContaRepository repository)
        {
            _repository = repository;
        }

        public async Task<Conta> Depositar(int contaId, decimal valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(valor), "O valor deve ser maior que zero.");
            }

            var conta = await ObterConta(contaId);
            conta.Saldo += valor;
            await _repository.Atualizar(conta);

            return conta;
        }

        public async Task<Conta> Sacar(int contaId, decimal valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(valor), "O valor deve ser maior que zero.");
            }

            var conta = await ObterConta(contaId);
            var taxa = conta.TipoConta.Equals("Corrente", StringComparison.OrdinalIgnoreCase) ? 5m : 0m;

            if (conta.Saldo < valor + taxa)
            {
                throw new InvalidOperationException("Saldo insuficiente.");
            }

            conta.Saldo -= valor + taxa;
            await _repository.Atualizar(conta);

            return conta;
        }

        private async Task<Conta> ObterConta(int contaId)
        {
            var conta = await _repository.BuscarPorId(contaId);

            return conta ?? throw new KeyNotFoundException("Conta não encontrada.");
        }
    }
}
