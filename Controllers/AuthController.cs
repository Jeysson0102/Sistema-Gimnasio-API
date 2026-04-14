using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Models;
using GymApi.DTOs;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace GymApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly GimnasioDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(GimnasioDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto login)
        {
            // 1. Buscar al usuario por nombre (UserName)
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == login.UserName);

            // 2. Verificar si existe y si la contraseña coincide (AQUÍ SIMULAMOS EL HASH POR AHORA)
            // NOTA: En tu base de datos pusimos "**HASH**" como contraseña temporal. 
            if (user == null || user.PasswordHash != login.Password)
            {
                return Unauthorized("Usuario o contraseña incorrectos.");
            }

            // 3. Buscar qué roles tiene asignados este usuario
            var userRoles = await _context.UserRoles
                .Where(ur => ur.UserId == user.UserId)
                .Include(ur => ur.Role)
                .ToListAsync();

            // 4. Crear los "Claims" (información que viaja dentro del Token)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim("UserId", user.UserId.ToString()) // Guardamos su ID por si lo necesitamos después
            };

            // Agregar cada rol que tenga al token
            foreach (var userRole in userRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, userRole.Role.Name));
            }

            // 5. Configurar la llave secreta para firmar el token
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 6. Generar el Token
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2), // El token expira en 2 horas
                signingCredentials: creds
            );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            // 7. Devolver el token al cliente
            return Ok(new { token = jwt });
        }
    }
}