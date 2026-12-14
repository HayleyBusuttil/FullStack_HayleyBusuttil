using Microsoft.AspNetCore.Mvc;

namespace PrintDoctor.Controllers
{
    public class PrintChecksController : Controller
    {
        public IActionResult New()
        {
            return View();
        }
    }
}
