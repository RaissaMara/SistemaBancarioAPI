using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBancarioAPI.DATA;
using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransacoesController : ControllerBase
    {
        private readonly BancoContext _context;

        public TransacoesController(BancoContext context)
        {
            _context = context;
        }

        [HttpPost("depositar")]
        public async Task<ActionResult<Transacao>> Depositar(DepositarDto dados)
        {
            if (dados.ContaId <= 0 || dados.Valor <= 0)
            {
                return BadRequest(new { mensagem = "ContaId deve ser válido e o valor deve ser maior que zero." });
            }

            var conta = await _context.Contas.FirstOrDefaultAsync(c => c.Id == dados.ContaId);

            if (conta is null)
            {
                return NotFound(new { mensagem = "Conta não encontrada." });
            }

            conta.Saldo += dados.Valor;

            var transacao = new Transacao
            {
                ContaId = conta.Id,
                Tipo = "Depósito",
                Valor = dados.Valor,
                Data = DateTime.UtcNow
            };

            _context.Transacoes.Add(transacao);
            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Depósito realizado com sucesso.", conta, transacao });
        }

        [HttpPost("sacar")]
        public async Task<ActionResult<Transacao>> Sacar(SacarDto dados)
        {
            if (dados.ContaId <= 0 || dados.Valor <= 0)
            {
                return BadRequest(new { mensagem = "ContaId deve ser válido e o valor deve ser maior que zero." });
            }

            var conta = await _context.Contas.FirstOrDefaultAsync(c => c.Id == dados.ContaId);

            if (conta is null)
            {
                return NotFound(new { mensagem = "Conta não encontrada." });
            }

            var taxa = conta.TipoConta.Equals("Corrente", StringComparison.OrdinalIgnoreCase) ? 5m : 0m;
            var valorTotal = dados.Valor + taxa;

            if (conta.Saldo < valorTotal)
            {
                return BadRequest(new { mensagem = "Saldo insuficiente." });
            }

            conta.Saldo -= valorTotal;

            var transacao = new Transacao
            {
                ContaId = conta.Id,
                Tipo = "Saque",
                Valor = dados.Valor,
                Data = DateTime.UtcNow
            };

            _context.Transacoes.Add(transacao);
            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Saque realizado com sucesso.", conta, transacao, taxa });
        }
    }

    /*
      POST /api/transacoes/depositar

      POST /api/transacoes/sacar
     */
}
