using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Repositories
{
    public interface IContaRepository
    {
        Task<List<Conta>> Listar();
        Task<Conta?> BuscarPorId(int id);
        Task Adicionar(Conta conta);
        Task Atualizar(Conta conta);
    }
}
