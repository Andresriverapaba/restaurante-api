using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestauranteElegant.Api.Data;
using RestauranteElegant.Api.Models;

namespace RestauranteElegant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly AppDbContext _db;
        public PedidosController(AppDbContext db)
        {
            _db = db;
        }

        // Crear pedido
        [HttpPost]
        public async Task<IActionResult> Create(Pedido pedido)
        {
            // Precio TOTAL con IVA ya incluido (tal cual viene del menú)
            pedido.Total = pedido.Detalles.Sum(d => d.UnitPrice * d.Cantidad);

            // Ajustar hora a Colombia
            var zonaColombia = TimeZoneInfo.FindSystemTimeZoneById("SA Pacific Standard Time");
            pedido.Fecha = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zonaColombia);

            _db.Pedidos.Add(pedido);
            await _db.SaveChangesAsync();

            // Cargar datos completos del pedido
            var pedidoCompleto = await _db.Pedidos
                .Include(p => p.Usuario)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Plato)
                .FirstOrDefaultAsync(p => p.Id == pedido.Id);

            // -----------------------------
            // FACTURA AUTOMÁTICA (IVA YA INCLUIDO)
            // -----------------------------
            var total = pedidoCompleto.Detalles.Sum(d => d.Cantidad * d.UnitPrice);

            // IVA incluido → lo desglosamos
            var subtotal = total / 1.19m;
            var iva = total - subtotal;

            var factura = new Factura
            {
                PedidoId = pedidoCompleto.Id,
                Fecha = DateTime.UtcNow.AddHours(-5),
                Subtotal = subtotal,
                Iva = iva,
                Total = total,
                Detalles = pedidoCompleto.Detalles.Select(d => new FacturaDetalle
                {
                    PlatoNombre = d.Plato?.Nombre ?? "Plato desconocido",
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.UnitPrice, // precio FINAL como en el menú
                    TotalLinea = d.UnitPrice * d.Cantidad
                }).ToList()
            };

            _db.Facturas.Add(factura);
            await _db.SaveChangesAsync();

            return Ok(pedidoCompleto);
        }

        // Obtener pedidos por usuario
        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> GetByUser(int usuarioId)
        {
            var orders = await _db.Pedidos
                .Include(p => p.Usuario)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Plato)
                .Where(p => p.UsuarioId == usuarioId)
                .OrderByDescending(p => p.Fecha)
                .ToListAsync();

            if (orders == null || orders.Count == 0)
                return NotFound("No se encontraron pedidos para este usuario.");

            return Ok(orders);
        }

        // Obtener todos los pedidos
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _db.Pedidos
                .Include(p => p.Usuario)
                .Include(p => p.Detalles)
                    .ThenInclude(d => d.Plato)
                .OrderByDescending(p => p.Fecha)
                .ToListAsync();

            return Ok(orders);
        }

        // Actualizar estado (PUT)
        [HttpPut("{id}/estado")]
        public async Task<IActionResult> UpdateStatusPut(int id, [FromBody] string nuevoEstado)
        {
            var pedido = await _db.Pedidos.FindAsync(id);
            if (pedido == null) return NotFound();

            pedido.Estado = nuevoEstado;
            await _db.SaveChangesAsync();

            return Ok(pedido);
        }

        // Actualizar estado (POST viejo)
        [HttpPost("{id}/status")]
        public async Task<IActionResult> UpdateStatusPost(int id, [FromBody] string estado)
        {
            var pedido = await _db.Pedidos.FindAsync(id);
            if (pedido == null) return NotFound();

            pedido.Estado = estado;
            await _db.SaveChangesAsync();

            return Ok(pedido);
        }

        // Eliminar pedido
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var pedido = await _db.Pedidos
                .Include(p => p.Detalles)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
                return NotFound();

            _db.PedidoDetalles.RemoveRange(pedido.Detalles);
            _db.Pedidos.Remove(pedido);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Pedido eliminado correctamente" });
        }
    }
}
