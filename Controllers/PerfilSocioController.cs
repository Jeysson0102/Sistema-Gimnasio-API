using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace GymApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "SOCIO")] // Solo los socios pueden entrar aquí
    public class PerfilSocioController : ControllerBase
    {
        private readonly GimnasioDbContext _context;

        public PerfilSocioController(GimnasioDbContext context)
        {
            _context = context;
        }

        // GET: api/perfilsocio/mi-historial
        [HttpGet("mi-historial")]
        public async Task<IActionResult> GetMiHistorial()
        {
            // Identifica al usuario por el Token JWT
            var userName = User.Identity?.Name;
            var socio = await _context.Socios.Include(s => s.User).FirstOrDefaultAsync(s => s.User.UserName == userName);
            
            if (socio == null) return NotFound("No se encontró el perfil del socio.");

            var asistencias = await _context.Asistencias
                .Where(a => a.SocioId == socio.SocioId)
                .ToListAsync();

            return Ok(asistencias);
        }

        // GET: api/perfilsocio/mi-plan
        [HttpGet("mi-plan")]
        public async Task<IActionResult> GetMiPlan()
        {
            var userName = User.Identity?.Name;
            var socio = await _context.Socios.Include(s => s.User).FirstOrDefaultAsync(s => s.User.UserName == userName);
            
            if (socio == null) return NotFound("No se encontró el perfil del socio.");

            var rutinas = await _context.Rutinas
                .Where(r => r.SocioId == socio.SocioId && r.Activa)
                .ToListAsync();

            return Ok(rutinas);
        }
    }
}