using Microsoft.AspNetCore.Mvc;
using ClinicaDental.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace ClinicaDental.Controllers
{
    public class AuthController : Controller
    {   
        //Inyeccion por constructor
        private readonly AuthService authservice;

        public AuthController(AuthService authservice)
        {
            this.authservice = authservice;
        }

        //Metodo para mandar a ka vista
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        //Metodo que procesa el Login desde la vista
        [HttpPost]
        public async Task<IActionResult> Login( string username, string password)
        {   
            //Llamamos al service para validar credenciales
            var user =  authservice.Login(username, password);

            //Si falla
            if(user == null)
            {
                TempData["Error"] = "Usuario o contraseña incorrectos";
                return RedirectToAction("Login");

            }

            //creando claims para obtener los datos del usuario

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username), 
                new Claim(ClaimTypes.Role, user.Rol)
            };

            
            //Cookies de autenticacion  
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            TempData["Success"] = "Bienvenido al Sistema";

            return RedirectToAction("Index", "Dashboard");
        }

        //Metodo para cerrar Sesión
        public async Task<IActionResult> Logout()
        {   
            //Elimina la cookie de autenticación
            await HttpContext.SignOutAsync();

            TempData["Success"] = "Sesión finalizada correctamente";
            return RedirectToAction("Login");
        }

        public IActionResult TestHash()
        {
            var hash = authservice.GenerarHash("123456");
            return Content(hash);
        }
    }
}
