using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Models;
using GymApi.DTOs;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Authorization;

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

        // =========================================================
        // 1. INICIO DE SESIÓN
        // =========================================================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto login)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == login.UserName);

            if (user == null || user.PasswordHash != login.Password)
            {
                return Unauthorized("Usuario o contraseña incorrectos.");
            }

            var userRoles = await _context.UserRoles
                .Where(ur => ur.UserId == user.UserId)
                .Include(ur => ur.Role)
                .ToListAsync();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim("UserId", user.UserId.ToString()) 
            };

            foreach (var userRole in userRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, userRole.Role.Name));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return Ok(new { token = jwt });
        }

        // =========================================================
        // 2. CREACIÓN DE CUENTA (Solo Admin)
        // =========================================================
        [HttpPost("registrar")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> RegistrarUsuario([FromBody] RegisterDto dto, [FromQuery] string nombreRol)
        {
            if (await _context.Users.AnyAsync(u => u.UserName == dto.UserName || u.Email == dto.Email))
            {
                return BadRequest("El nombre de usuario o el correo ya están en uso.");
            }

            var rol = await _context.Roles.FirstOrDefaultAsync(r => r.Name == nombreRol.ToUpper());
            if (rol == null)
            {
                return BadRequest("El rol especificado no existe en la base de datos.");
            }

            var nuevoUsuario = new User
            {
                UserName = dto.UserName,
                Email = dto.Email,
                PasswordHash = dto.PasswordHash,
                PhoneNumber = dto.PhoneNumber,
                NormalizedUserName = dto.UserName.ToUpper(),
                NormalizedEmail = dto.Email.ToUpper(),      
                CreatedAt = DateTime.Now,
                IsActive = true
            };
            
            _context.Users.Add(nuevoUsuario);
            await _context.SaveChangesAsync(); 

            var userRole = new UserRole
            {
                UserId = nuevoUsuario.UserId,
                RoleId = rol.RoleId,
                AssignedAt = DateTime.Now
            };

            _context.UserRoles.Add(userRole);
            await _context.SaveChangesAsync();

            return Ok(new { 
                mensaje = "Usuario creado con éxito.",
                nuevoUserId = nuevoUsuario.UserId,
                rolAsignado = rol.Name
            });
        }

        // =========================================================
        // 3. VER TODOS LOS USUARIOS (Solo Admin)
        // =========================================================
        [HttpGet("usuarios")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> GetUsuarios()
        {
            var usuarios = await _context.Users
                .Select(u => new 
                {
                    u.UserId,
                    u.UserName,
                    u.Email,
                    u.PhoneNumber,
                    u.IsActive,
                    u.CreatedAt,
                    Roles = u.UserRoles.Select(ur => ur.Role.Name).ToList() 
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        // =========================================================
        // 4. ACTUALIZAR USUARIO (Solo Admin)
        // =========================================================
        [HttpPut("usuarios/{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> ActualizarUsuario(int id, [FromBody] UpdateUserDto dto)
        {
            // Buscamos si el usuario existe
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { mensaje = "El usuario no existe." });

            // Validamos que el nuevo correo no le pertenezca ya a otra persona
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email && u.UserId != id))
            {
                return BadRequest("El correo ingresado ya está en uso por otro usuario.");
            }

            // Actualizamos solo los campos permitidos
            user.Email = dto.Email;
            user.NormalizedEmail = dto.Email.ToUpper();
            user.PhoneNumber = dto.PhoneNumber;
            user.IsActive = dto.IsActive;
            user.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return NoContent(); // 204 Verde: Actualización exitosa
        }

        // =========================================================
        // 5. ELIMINAR USUARIO (Solo Admin)
        // =========================================================
        [HttpDelete("usuarios/{id}")]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> EliminarUsuario(int id)
        {
            var user = await _context.Users.FindAsync(id);
            
            if (user == null) return NotFound(new { mensaje = "El usuario no existe." });

            // Al eliminar el usuario, la base de datos (por el ON DELETE CASCADE) 
            // eliminará automáticamente su registro de Socio o Entrenador asociado.
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent(); // 204 Verde: Eliminación exitosa
        }
    }
}