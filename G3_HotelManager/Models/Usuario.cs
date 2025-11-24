using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace G3_HotelManager.Models
{
    public class Usuario
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required, StringLength(70)]
        public string NombreUsuario { get; set; }
        [Required, StringLength(100)]
        public string Correo { get; set; }
        [Required, StringLength(20)]
        public string Contraseña { get; set; }
        //FK
        public int RolId { get; set; }
        public Rol Rol { get; set; }
        //1-M
        public ICollection<Reserva> Reservas { get; set; }

    }
}
