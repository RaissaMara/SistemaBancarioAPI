using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBancarioAPI.DATA;
using SistemaBancarioAPI.DTOs;
using SistemaBancarioAPI.Models;

namespace SistemaBancarioAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContasController : ControllerBase
    {
        private readonly BancoContext _context;

        public ContasController(BancoContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Conta>>> Listar()
        {
            var contas = await _context.Contas.AsNoTracking().ToListAsync();
            return Ok(contas);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Conta>> BuscarPorId(int id)
        {
            var conta = await _context.Contas.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

            if (conta is null)
            {
                return NotFound(new { mensagem = "Conta não encontrada." });
            }

            return Ok(conta);
        }

        [HttpPost]
        public async Task<ActionResult<Conta>> Criar(ContaCreateDto dados)
        {
            if (string.IsNullOrWhiteSpace(dados.Titular) || string.IsNullOrWhiteSpace(dados.TipoConta))
            {
                return BadRequest(new { mensagem = "Titular e tipo da conta são obrigatórios." });
            }

            var conta = new Conta
            {
                Titular = dados.Titular.Trim(),
                TipoConta = dados.TipoConta.Trim(),
                Saldo = 0
            };

            _context.Contas.Add(conta);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(BuscarPorId), new { id = conta.Id }, conta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(int id, Conta dados)
        {
            if (string.IsNullOrWhiteSpace(dados.Titular) || string.IsNullOrWhiteSpace(dados.TipoConta))
            {
                return BadRequest(new { mensagem = "Titular e tipo da conta são obrigatórios." });
            }

            var conta = await _context.Contas.FirstOrDefaultAsync(c => c.Id == id);

            if (conta is null)
            {
                return NotFound(new { mensagem = "Conta não encontrada." });
            }

            conta.Titular = dados.Titular.Trim();
            conta.TipoConta = dados.TipoConta.Trim();

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var conta = await _context.Contas.FirstOrDefaultAsync(c => c.Id == id);

            if (conta is null)
            {
                return NotFound(new { mensagem = "Conta não encontrada." });
            }

            _context.Contas.Remove(conta);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    /* 
     GET /api/contas

     GET /api/contas/{id}

     POST /api/contas

     PUT /api/contas/{id}
    
     DELETE / api / contas /{id}
    */
        
}
