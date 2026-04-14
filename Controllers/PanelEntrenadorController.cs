using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace GymApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ENTRENADOR")] // Solo el Entrenador puede entrar aquí
    public class PanelEntrenadorController : ControllerBase
    {
        private readonly GimnasioDbContext _context;

        public PanelEntrenadorController(GimnasioDbContext context)
        {
            _context = context;
        }

        // GET: api/panelentrenador/mis-socios
        [HttpGet("mis-socios")]
        public async Task<IActionResult> GetMisSocios()
        {
            // Identifica al entrenador por su Token
            var userName = User.Identity?.Name;
            var entrenador = await _context.Entrenadores
                                           .Include(e => e.User)
                                           .FirstOrDefaultAsync(e => e.User.UserName == userName);

            if (entrenador == null) return NotFound("No se encontró el perfil del entrenador.");

            // Busca en la tabla intermedia (SocioEntrenador) los socios asignados a él
            var misSocios = await _context.SocioEntrenadors
                .Where(se => se.EntrenadorId == entrenador.EntrenadorId && se.Activo)
                .Include(se => se.Socio)
                    .ThenInclude(s => s.User) // Para traer el nombre del socio
                .Select(se => new {
                    se.SocioId,
                    NombreSocio = se.Socio.User.UserName,
                    se.FechaAsignacion
                })
                .ToListAsync();

            return Ok(misSocios);
        }
    }
}