using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace GymApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")] // Solo administradores
    public class MembresiasController : ControllerBase
    {
        private readonly GimnasioDbContext _context;

        public MembresiasController(GimnasioDbContext context)
        {
            _context = context;
        }

        // 1. LEER TODO (GET)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Membresia>>> GetMembresias()
        {
            return await _context.Membresias.ToListAsync();
        }

        // 2. LEER UNO (GET por ID)
        [HttpGet("{id}")]
        public async Task<ActionResult<Membresia>> GetMembresia(int id)
        {
            var membresia = await _context.Membresias.FindAsync(id);
            if (membresia == null) return NotFound();
            return membresia;
        }

        // 3. CREAR (POST)
        [HttpPost]
        public async Task<ActionResult<Membresia>> PostMembresia(Membresia membresia)
        {
            membresia.CreatedAt = DateTime.Now;
            _context.Membresias.Add(membresia);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetMembresia), new { id = membresia.MembresiaId }, membresia);
        }

        // 4. ACTUALIZAR (PUT)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMembresia(int id, Membresia membresia)
        {
            if (id != membresia.MembresiaId) return BadRequest();

            _context.Entry(membresia).State = EntityState.Modified;

            try {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException) {
                if (!_context.Membresias.Any(e => e.MembresiaId == id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        // 5. BORRAR (DELETE)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMembresia(int id)
        {
            var membresia = await _context.Membresias.FindAsync(id);
            if (membresia == null) return NotFound();

            _context.Membresias.Remove(membresia);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}