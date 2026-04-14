using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace GymApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")] // <--- ¡La magia de la seguridad!
    public class MembresiasController : ControllerBase
    {
        private readonly GimnasioDbContext _context;

        public MembresiasController(GimnasioDbContext context)
        {
            _context = context;
        }

        // GET: api/membresias
        [HttpGet]
        public async Task<IActionResult> GetMembresias()
        {
            var membresias = await _context.Membresias.ToListAsync();
            return Ok(membresias);
        }
    }
}