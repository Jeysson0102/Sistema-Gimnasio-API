using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace GymApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ENTRENADOR")] // Solo el Entrenador gestiona esto
    public class RutinasController : ControllerBase
    {
        private readonly GimnasioDbContext _context;

        public RutinasController(GimnasioDbContext context)
        {
            _context = context;
        }

        // GET: api/rutinas
        [HttpGet]
        public async Task<IActionResult> GetRutinas()
        {
            return Ok(await _context.Rutinas.ToListAsync());
        }

        // POST: api/rutinas
        [HttpPost]
        public async Task<IActionResult> CrearRutina([FromBody] Rutina nuevaRutina)
        {
            nuevaRutina.FechaInicio = DateOnly.FromDateTime(DateTime.Now);
            _context.Rutinas.Add(nuevaRutina);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Plan de entrenamiento asignado.", rutina = nuevaRutina });
        }
    }
}