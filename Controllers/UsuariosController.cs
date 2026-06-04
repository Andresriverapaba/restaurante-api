using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestauranteElegant.Api.Data;
using RestauranteElegant.Api.Models;
using RestauranteElegant.Api.Services;
using System.Security.Claims;

namespace RestauranteElegant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly JwtTokenService _jwt;

        public UsuariosController(AppDbContext db, JwtTokenService jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        // ---- DTOs ----
        public record RegisterDto(string Nombre, string Email, string Password);
        public record LoginDto(string Email, string Password);

        // -------------------- REGISTRO --------------------
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (await _db.Usuarios.AnyAsync(x => x.Email == dto.Email))
                return BadRequest("Email ya usado");

            var usuario = new Usuario
            {
                Nombre = dto.Nombre,
                Email = dto.Email,
                Rol = "Cliente"
            };

            usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            _db.Usuarios.Add(usuario);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                usuario.Id,
                usuario.Nombre,
                usuario.Email,
                usuario.Rol
            });
        }

        // -------------------- LOGIN --------------------
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _db.Usuarios.FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (user == null)
                return Unauthorized("Credenciales inválidas");

            bool ok = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

            if (!ok)
                return Unauthorized("Credenciales inválidas");

            // generar token
            var token = _jwt.GenerateToken(user.Email, user.Rol);

            return Ok(new
            {
                token,
                user = new
                {
                    user.Id,
                    user.Nombre,
                    user.Email,
                    user.Rol
                }
            });
        }

        // -------------------- EJEMPLO DE RUTA PROTEGIDA --------------------
        [HttpGet("profile")]
        [Authorize]
        public IActionResult Profile()
        {
            var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var rol = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            return Ok(new { email, rol });
        }
    }
}
