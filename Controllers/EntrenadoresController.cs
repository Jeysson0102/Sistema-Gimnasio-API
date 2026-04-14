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
    }
}