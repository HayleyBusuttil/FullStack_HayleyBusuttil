using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrintDoctor.Repositories;
using System.Security.Claims;

namespace PrintDoctor.Controllers
{
    [Authorize]   // every page here needs a signed-in user
    public class PrintChecksController : Controller
    {
        private IPrintCheckRepository printCheckRepository;

        public PrintChecksController(IPrintCheckRepository pcr)
        {
            printCheckRepository = pcr;
        }

        // The signed-in user's id, read from the session cookie
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public IActionResult New()
        {
            return View();
        }

        public IActionResult History()
        {
            var checks = printCheckRepository.GetAllForUser(UserId);
            return View(checks);
        }
    }
}