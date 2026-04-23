
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaDental.Controllers
{

    [Authorize]
    [ResponseCache(NoStore =true, Location = ResponseCacheLocation.None)]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
