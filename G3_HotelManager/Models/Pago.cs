using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace G3_HotelManager.Models
{
    public class Pago
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        public DateTime FechaPago { get; set; }
        [Required]
        public double Total { get; set; }
        [Required, StringLength(50)]
        public string MetodoDePago { get; set; }
        //FK
        public int FacturaId { get; set; }
        public Factura Factura { get; set; }
    }
}
