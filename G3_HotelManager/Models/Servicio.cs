using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace G3_HotelManager.Models
{
    public class Servicio
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required, StringLength(50)]
        public string Nombre { get; set; }
        [Required]
        public double Precio { get; set; }
        [Required, StringLength(100)]
        public string Descripcion { get; set; }
        //1-M
        public ICollection<Reserva> Reservas { get; set; }
    }
}
