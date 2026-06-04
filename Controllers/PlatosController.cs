using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestauranteElegant.Api.Data;
using RestauranteElegant.Api.Models;

namespace RestauranteElegant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlatosController : ControllerBase
    {
        private readonly AppDbContext _db;

        public PlatosController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/platos
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var platos = await _db.Platos
                .Where(p => p.IsActive)
                .ToListAsync();

            return Ok(platos);
        }

        // GET: api/platos/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var plato = await _db.Platos.FindAsync(id);

            if (plato == null)
                return NotFound();

            return Ok(plato);
        }

        // POST: api/platos
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Plato plato)
        {
            if (plato == null)
                return BadRequest("Datos inválidos");

            _db.Platos.Add(plato);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = plato.Id }, plato);
        }

        // PUT: api/platos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Plato plato)
        {
            if (id != plato.Id)
                return BadRequest("ID no coincide");

            var existente = await _db.Platos.FindAsync(id);
            if (existente == null)
                return NotFound();

            existente.Nombre = plato.Nombre;
            existente.Precio = plato.Precio;
            existente.IsActive = plato.IsActive;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/platos/5 (desactiva el plato)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var plato = await _db.Platos.FindAsync(id);
            if (plato == null)
                return NotFound();

            plato.IsActive = false;
            await _db.SaveChangesAsync();

            return NoContent();

        }

        // GET: api/platos/todos (incluye eliminados)
        [HttpGet("todos")]
        public async Task<IActionResult> GetAllIncludingDeleted()
        {
            var platos = await _db.Platos.ToListAsync();
            return Ok(platos);
        }

        // PUT: api/platos/restaurar/5
        [HttpPut("restaurar/{id}")]
        public async Task<IActionResult> Restaurar(int id)
        {
            var plato = await _db.Platos.FindAsync(id);
            if (plato == null)
                return NotFound();

            plato.IsActive = true;
            await _db.SaveChangesAsync();

            return Ok(plato);
        }

    }
}
