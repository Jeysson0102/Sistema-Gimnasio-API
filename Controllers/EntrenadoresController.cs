using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace GymApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")] // Solo el Admin gestiona entrenadores
    public class EntrenadoresController : ControllerBase
    {
        private readonly GimnasioDbContext _context;

        public EntrenadoresController(GimnasioDbContext context)
        {
            _context = context;
        }

        // GET: api/entrenadores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Entrenadore>>> GetEntrenadores()
        {
            return await _context.Entrenadores.Include(e => e.User).ToListAsync();
        }

        // POST: api/entrenadores
        [HttpPost]
        public async Task<ActionResult<Entrenadore>> PostEntrenador(Entrenadore entrenador)
        {
            entrenador.FechaIngreso = DateOnly.FromDateTime(DateTime.Now);
            _context.Entrenadores.Add(entrenador);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Entrenador registrado con éxito.", data = entrenador });
        }

        // POST: api/entrenadores/asignar-socio
        [HttpPost("asignar-socio")]
        public async Task<IActionResult> AsignarSocio([FromBody] SocioEntrenador asignacion)
        {
            // Verificamos que el socio exista
            var socioExiste = await _context.Socios.AnyAsync(s => s.SocioId == asignacion.SocioId);
            if (!socioExiste) return BadRequest($"No existe un socio con el ID {asignacion.SocioId}");

            // Verificamos que el entrenador exista
            var entrenadorExiste = await _context.Entrenadores.AnyAsync(e => e.EntrenadorId == asignacion.EntrenadorId);
            if (!entrenadorExiste) return BadRequest($"No existe un entrenador con el ID {asignacion.EntrenadorId}");

            // Si ambos existen, creamos el vínculo
            asignacion.FechaAsignacion = DateOnly.FromDateTime(DateTime.Now);
            asignacion.Activo = true;
            
            _context.SocioEntrenadors.Add(asignacion);
            await _context.SaveChangesAsync();
            
            return Ok(new { mensaje = "Socio asignado al entrenador correctamente." });
        }
    }
}