using Microsoft.EntityFrameworkCore;
using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.DATA
{
    public class BancoContext : DbContext
    {
        public BancoContext(DbContextOptions<BancoContext> options)
        : base(options) { }
       
        

        public DbSet<Conta> Contas { get; set; }

        public DbSet<Transacao> Transacoes { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}
