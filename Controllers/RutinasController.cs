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

        // PUT: api/rutinas/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRutina(int id, Rutina rutina)
        {
            if (id != rutina.RutinaId) return BadRequest("El ID de la URL debe coincidir con el ID del cuerpo JSON.");

            _context.Entry(rutina).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Rutinas.Any(e => e.RutinaId == id)) return NotFound("La rutina no existe en la base de datos.");
                else throw;
            }

            return NoContent(); // Devuelve el 204 Verde
        }

        // DELETE: api/rutinas/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRutina(int id)
        {
            var rutina = await _context.Rutinas.FindAsync(id);
            
            if (rutina == null)
            {
                return NotFound(new { mensaje = "La rutina que intentas eliminar no existe." });
            }

            _context.Rutinas.Remove(rutina);
            await _context.SaveChangesAsync();

            return NoContent(); // Devuelve 204 Verde indicando que se borró con éxito
        }
    }
}