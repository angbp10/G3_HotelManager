using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace G3_HotelManager.Models
{
    public class Reserva
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        // Validacíon para la fecha de reserva
        [Required(ErrorMessage = "La Fecha de Creación de la Reserva es obligatoria.")]
        public DateOnly FechaReserva { get; set; }
        // Validacion para la fecha de entrada
        [Required(ErrorMessage = "La fecha de entrada es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha entrada")]
        public DateTime FechaEntrada { get; set; }
        // Vidacion para salida
        [Required(ErrorMessage = "La fecha de salida es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha salida")]
        public DateTime FechaSalida { get; set; }
        [Required, StringLength(50)]
        public string Estado { get; set; }
        //FK
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }
        public int HabitacionId { get; set; }
        public Habitacion Habitacion { get; set; }
        public int ServicioId { get; set; }
        public Servicio Servicio { get; set; }
        //1-1
        public Factura Factura { get; set; }
    }
}
