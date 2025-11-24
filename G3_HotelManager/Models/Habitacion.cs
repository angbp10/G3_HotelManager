using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace G3_HotelManager.Models
{
    public class Habitacion
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        public int NumeroHabitacion { get; set; }
        [Required, StringLength(50)]
        public string Tipo { get; set; }
        [Required, StringLength(50)]
        public string Capacidad { get; set; }
        [Required, StringLength(200)]
        public string Descripcion { get; set; }
        [Required]
        public double Precio { get; set; }
        [Required, StringLength(50)]
        public string Estado { get; set; }
        //1-M
        public ICollection<Reserva> Reservas { get; set; }
    }
}
