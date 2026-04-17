using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace GymApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")]
    public class SociosController : ControllerBase
    {
        private readonly GimnasioDbContext _context;

        public SociosController(GimnasioDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Socio>>> GetSocios()
        {
            return await _context.Socios.Include(s => s.User).ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Socio>> PostSocio(Socio socio)
        {
            socio.FechaRegistro = DateOnly.FromDateTime(DateTime.Now);
            _context.Socios.Add(socio);
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Socio creado", data = socio });
        }

        // PUT: api/socios/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSocio(int id, Socio socio)
        {
            if (id != socio.SocioId) return BadRequest("El ID de la URL debe coincidir con el ID del cuerpo JSON.");

            _context.Entry(socio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Socios.Any(e => e.SocioId == id)) return NotFound("Socio no encontrado.");
                else throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSocio(int id)
        {
            var socio = await _context.Socios.FindAsync(id);
            if (socio == null) return NotFound();

            _context.Socios.Remove(socio);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}