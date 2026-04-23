using System.ComponentModel.DataAnnotations;
using ClinicaDental.Models;
namespace ClinicaDental.ViewModelos
{
    public class UsuarioCreateViewModel
    {

        [Required(ErrorMessage = "El usuario es obligatorio")]
        [StringLength(50, MinimumLength = 4 , ErrorMessage = "El usuario debe tener entre 4 y 50 caracteres")]
        public string Username  { get; set; } = "";

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener mínimo 6 caracteres")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Debe confirmar la contraseña")]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
        public string ConfirmPassword { get; set; } = "";

        [Required(ErrorMessage = "Debe seleccionar un rol")]
        public int IdRol { get; set; }

        public string Rol { get; set; } = "";

        public List<Rol> ListaRoles { get; set; } = new List<Rol>();

        public int Id { get; set; }
    }
}
