using System.ComponentModel.DataAnnotations;
namespace G3_HotelManager.ViewModels
{
    public class UsuarioVM
    {
        // Validación de la longitud para el nombre de usuariooooooo
        [Required(ErrorMessage = "El Nombre de usuario es obligatorio.")]
        [StringLength(70, ErrorMessage = "El nombre no puede exceder los 50 caracteres.")]
        public string Nombre { get; set; }

        // Validación para el correo 
        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido.")]
        [StringLength(100, ErrorMessage = "El correo no puede exceder los 100 caracteres.")]
        public string Correo { get; set; }

        // Validación para la contraseña 
        [Required(ErrorMessage = "La Contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        public string Contraseña { get; set; }

        // Validación para la comparación de contraseña
        [Required(ErrorMessage = "Es obligario repetir la contraseña.")]
        [DataType(DataType.Password)]
        [Compare("Contraseña", ErrorMessage = "Las contraseñas no coinciden.")]
        public string RepetirContraseña { get; set; }

        // Validación para asinar un rol al usuario
        [Required(ErrorMessage = "Debe asignar un Rol al usuario.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un Rol válido.")]
        public int RolId { get; set; }
    }
}
