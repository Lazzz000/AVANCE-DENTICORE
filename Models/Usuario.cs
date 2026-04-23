namespace ClinicaDental.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Rol { get; set; } = "";
        public bool Activo { get; set; } = true;

        public int IdRol { get; set; }
    }
}
