using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBancarioAPI.Authentication;
using SistemaBancarioAPI.DATA;
using SistemaBancarioAPI.DTOs;

namespace SistemaBancarioAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly BancoContext _context;
        private readonly JwtService _jwtService;

        public AuthController(BancoContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dados)
        {
            if (string.IsNullOrWhiteSpace(dados.Login) || string.IsNullOrWhiteSpace(dados.Senha))
            {
                return BadRequest(new { mensagem = "Login e senha são obrigatórios." });
            }

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u =>
                u.Login == dados.Login && u.Senha == dados.Senha);

            if (usuario is null)
            {
                return Unauthorized(new { mensagem = "Login ou senha inválidos." });
            }

            var token = _jwtService.GerarToken(usuario);

            return Ok(new
            {
                token,
                usuario = new
                {
                    usuario.Id,
                    usuario.Login,
                    usuario.Perfil
                }
            });
        }
    }

    /*
       POST /api/auth/login
     */
}
