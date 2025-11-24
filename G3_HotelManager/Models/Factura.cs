using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace G3_HotelManager.Models
{
    public class Factura
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        // Validacion para la fecha de emision
        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaEmision { get; set; }
        // Validaciones para el total
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "El total debe ser mayor a cero.")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18, 2)")]
        public double Total { get; set; }
        [Required, StringLength(50)]
        public string MetodoPago { get; set; }
        [Required, StringLength(50)]
        public string Estado { get; set; }
        //FK
        public int ReservaId { get; set; }
        public Reserva Reserva { get; set; }
        //1-M
        public ICollection<Pago> Pagos { get; set; }
    }
}
