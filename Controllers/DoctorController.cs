using Microsoft.AspNetCore.Mvc;

namespace ClinicaDental.Controllers
{
    public class DoctorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
