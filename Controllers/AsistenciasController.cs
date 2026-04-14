using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace GymApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ENTRENADOR")] // <--- Solo los entrenadores entran aquí
    public class AsistenciasController : ControllerBase
    {
        private readonly GimnasioDbContext _context;

        public AsistenciasController(GimnasioDbContext context)
        {
            _context = context;
        }

        // GET: api/asistencias
        [HttpGet]
        public async Task<IActionResult> GetAsistencias()
        {
            var asistencias = await _context.Asistencias.ToListAsync();
            return Ok(asistencias);
        }
    }
}