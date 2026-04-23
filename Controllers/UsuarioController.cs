using ClinicaDental.DAO;
using ClinicaDental.Helpers;
using ClinicaDental.Models;
using ClinicaDental.Services.UsuarioService;
using ClinicaDental.ViewModelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaDental.Controllers
{
    [Authorize(Roles = Roles.Admin)]
    public class UsuarioController : Controller
    {
        private readonly UsuarioService usuarioService;
        private readonly RolDAO rolDAO;

        public UsuarioController(UsuarioService usuarioService, RolDAO rolDAO)
        {
            this.usuarioService = usuarioService;
            this.rolDAO = rolDAO;
        }

        public IActionResult IndexUsuario()
        {
            var lista = usuarioService.ListarUsuarios();
            return View(lista);
        }


        [HttpGet]
        public IActionResult CrearUsuario()
        {
            var model = new UsuarioCreateViewModel();

            model.ListaRoles = rolDAO.ListarRoles();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(UsuarioCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.ListaRoles = rolDAO.ListarRoles();
                return View(model);
            }

            usuarioService.RegistrarUsuario(
                    model.Username,
                    model.Password,
                    model.IdRol
                );

            return RedirectToAction("IndexUsuario");
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var usuario = usuarioService.ObtenerPorId(id);

            if (usuario == null)
                return NotFound();

            var model = new UsuarioCreateViewModel
            {
                Id = usuario.Id,
                Username = usuario.Username,
                IdRol = usuario.IdRol,
                ListaRoles = rolDAO.ListarRoles()
            };

            return View("CrearUsuario", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(UsuarioCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.ListaRoles = rolDAO.ListarRoles();
                return View("CrearUsuario", model);
            }

            //Validación de confirmación
            if (!string.IsNullOrEmpty(model.Password) &&
                model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Las contraseñas no coinciden");
                model.ListaRoles = rolDAO.ListarRoles();
                return View("CrearUsuario", model);
            }

            usuarioService.ActualizarUsuario(model);
            return RedirectToAction("IndexUsuario");

        }

        public IActionResult CambiarEstado(int id, bool activo)
        {
            usuarioService.CambiarEstado(id, activo);

            TempData["success"] = activo
                ? "Usuario activado correctamente"
                : "Usuario desactivado correctamente";

            return RedirectToAction("IndexUsuario");
        }


    }
}

