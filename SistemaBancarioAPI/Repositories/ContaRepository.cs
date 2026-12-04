using Microsoft.EntityFrameworkCore;
using SistemaBancarioAPI.DATA;
using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Repositories
{
    public class ContaRepository : IContaRepository
    {
        private readonly BancoContext _context;

        public ContaRepository(BancoContext context)
        {
            _context = context;
        }

        public async Task<List<Conta>> Listar()
        {
            return await _context.Contas.AsNoTracking().ToListAsync();
        }

        public async Task<Conta?> BuscarPorId(int id)
        {
            return await _context.Contas.FirstOrDefaultAsync(conta => conta.Id == id);
        }

        public async Task Adicionar(Conta conta)
        {
            await _context.Contas.AddAsync(conta);
            await _context.SaveChangesAsync();
        }

        public async Task Atualizar(Conta conta)
        {
            _context.Contas.Update(conta);
            await _context.SaveChangesAsync();
        }
    }
}
