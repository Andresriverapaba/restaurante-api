using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestauranteElegant.Api.Data;
using RestauranteElegant.Api.Models;

namespace RestauranteElegant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacturasController : ControllerBase
    {
        private readonly AppDbContext _db;
        public FacturasController(AppDbContext db)
        {
            _db = db;
        }
        [HttpPost("{pedidoId}")]
        public async Task<IActionResult> CrearFactura(int pedidoId)
        {
            var pedido = await _db.Pedidos
                .Include(p => p.Detalles)
                .ThenInclude(d => d.Plato)
                .FirstOrDefaultAsync(p => p.Id == pedidoId);

            if (pedido == null)
                return NotFound("Pedido no encontrado");

            // Los precios ya incluyen IVA (19%).
            // Se debe extraer el IVA, NO sumarlo.
            decimal subtotal = 0;
            decimal ivaTotal = 0;

            foreach (var d in pedido.Detalles)
            {
                // Precio final que ya tiene IVA
                var precioFinal = d.UnitPrice;

                // Extraer IVA del precio final
                var baseSinIva = precioFinal / 1.19m;
                var ivaUnitario = precioFinal - baseSinIva;

                subtotal += baseSinIva * d.Cantidad;
                ivaTotal += ivaUnitario * d.Cantidad;
            }

            decimal total = subtotal + ivaTotal;

            var factura = new Factura
            {
                PedidoId = pedido.Id,
                Fecha = DateTime.UtcNow.AddHours(-5),
                Subtotal = Math.Round(subtotal, 2),
                Iva = Math.Round(ivaTotal, 2),
                Total = Math.Round(total, 2),

                Detalles = pedido.Detalles.Select(d =>
                {
                    var precioFinal = d.UnitPrice;
                    var baseSinIva = precioFinal / 1.19m;

                    return new FacturaDetalle
                    {
                        PlatoNombre = d.Plato?.Nombre ?? "Plato desconocido",
                        Cantidad = d.Cantidad,
                        PrecioUnitario = precioFinal,     // Precio final mostrado
                        TotalLinea = precioFinal * d.Cantidad
                    };
                }).ToList()
            };

            _db.Facturas.Add(factura);
            await _db.SaveChangesAsync();

            return Ok(factura);
        }


        // Obtener factura por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFactura(int id)
        {
            var factura = await _db.Facturas
                .Include(f => f.Detalles)
                .Include(f => f.Pedido)
                .ThenInclude(p => p.Usuario)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (factura == null) return NotFound();
            return Ok(factura);
        }

        // Obtener factura por PedidoId
        [HttpGet("pedido/{pedidoId}")]
        public async Task<IActionResult> GetByPedido(int pedidoId)
        {
            var factura = await _db.Facturas
                .Include(f => f.Detalles)
                .Include(f => f.Pedido)
                .ThenInclude(p => p.Usuario)
                .FirstOrDefaultAsync(f => f.PedidoId == pedidoId);

            if (factura == null)
                return NotFound("Factura no encontrada para este pedido.");

            return Ok(factura);
        }

        // Obtener todas las facturas (Admin)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var facturas = await _db.Facturas
                .Include(f => f.Pedido)
                .Include(f => f.Pedido.Usuario)
                .OrderByDescending(f => f.Fecha)
                .ToListAsync();

            return Ok(facturas);
        }
    }
}
