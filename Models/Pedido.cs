using System;

namespace RestauranteElegant.Api.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public string Estado { get; set; } = "Pendiente"; // Pendiente, Preparando, Listo, Entregado, Cancelado
        public decimal Total { get; set; }
        public List<PedidoDetalle> Detalles { get; set; } = new();
    }

    public class PedidoDetalle
    {
        public int Id { get; set; }
        public int PedidoId { get; set; }
        public Pedido? Pedido { get; set; }
        public int PlatoId { get; set; }
        public Plato? Plato { get; set; }
        public int Cantidad { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
