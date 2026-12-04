using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Services
{
    public interface IContaService
    {
        Task<Conta> Depositar(int contaId, decimal valor);
        Task<Conta> Sacar(int contaId, decimal valor);

    }
}
