using ClinicaDental.DAO;
using ClinicaDental.Models;
using Microsoft.AspNetCore.Identity;

namespace ClinicaDental.Services
{
    public class AuthService
    {   
        //Inyeccion por Constructor, mejor práctica q lo que enseña pintado con su autowired xd
        private readonly UsuarioDAO usuarioDAO;

        public AuthService(UsuarioDAO usuarioDAO)
        {
            this.usuarioDAO = usuarioDAO;
        }

        // Método que valida si un usuario puede iniciar sesión
        public Usuario? Login(string username , string password)
        {   
            //Buscamos el usuario en la BD
            var user = usuarioDAO.ObtenerUsuario(username);

            //Si usuario no existe -> Falla
            if(user == null)
            {
                return null;
            }

            // Si existe pero está inactivo -> Falla

            if (!user.Activo)
            {
                return null;
            }

            
            // Creamos el hasher
            var hasher = new PasswordHasher<Usuario>();

            // Comparamos password ingresado  = hash guardado
            var result = hasher.VerifyHashedPassword(user, user.PasswordHash, password);

            // Si coincide Login correcto
            if(result == PasswordVerificationResult.Success)
            {
                return user;
            }

            //Si no Falla

            return null;

        }


        //Método para crear contraseñas hasheadas (Temporal en este service)
        public   string GenerarHash(string password)
        {
            var hasher = new PasswordHasher<Usuario>();
            //Generamos una contraseña hasheada
            return hasher.HashPassword(new Usuario() , password);
        }

        
        
       
    }
}
