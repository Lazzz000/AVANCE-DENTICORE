using ClinicaDental.DAO;
using ClinicaDental.Models;
using ClinicaDental.ViewModelos;
using Microsoft.AspNetCore.Identity;

namespace ClinicaDental.Services.UsuarioService

{
    public class UsuarioService
    {
        private readonly UsuarioDAO usuarioDAO;

        private readonly AuthService authService;

        public UsuarioService(UsuarioDAO usuarioDAO , AuthService authService)
        {
            this.usuarioDAO = usuarioDAO;
            this.authService = authService;
        }

      

        public void RegistrarUsuario(string username, string password, int idRol)
        {
            var user = new Usuario();

            user.Username = username;
            user.PasswordHash = authService.GenerarHash(password);
            user.IdRol = idRol;
            user.Activo = true;

            usuarioDAO.RegistrarUsuario(user);
        }

        public List<Usuario> ListarUsuarios()
        {
            return usuarioDAO.ListarUsuarios();
        }

        public Usuario? ObtenerPorId(int id)
        {
            return usuarioDAO.ObtenerPorId(id);
        }

        public void ActualizarUsuario(UsuarioCreateViewModel model)
        {
            // 1. Obtener usuario actual
            var usuario = usuarioDAO.ObtenerPorId(model.Id);

            if (usuario == null)
                return;

            // 2. Actualizar datos básicos
            usuario.Username = model.Username;
            usuario.IdRol = model.IdRol;

            // 3. Solo si escribió nueva contraseña
            if (!string.IsNullOrEmpty(model.Password))
            {
                usuario.PasswordHash = authService.GenerarHash(model.Password);
            }

            // 4. Guardar
            usuarioDAO.ActualizarUsuario(usuario);
        }

        public void CambiarEstado(int id, bool activo)
        {
            usuarioDAO.CambiarEstadoUsuario(id, activo);
        }
    }
}
