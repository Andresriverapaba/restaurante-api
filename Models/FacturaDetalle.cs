using System.ComponentModel.DataAnnotations;

namespace RestauranteElegant.Api.Models
{
    public class FacturaDetalle
    {
        [Key]
        public int Id { get; set; }

        public int FacturaId { get; set; }
        public Factura Factura { get; set; }

        public string PlatoNombre { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal TotalLinea { get; set; }
    }
}
