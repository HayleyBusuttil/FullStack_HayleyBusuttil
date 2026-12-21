using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrintDoctor.Repositories;
using System.Security.Claims;
using PrintDoctor.Models.ViewModels;
using PrintDoctor.Services;

namespace PrintDoctor.Controllers
{
    [Authorize]   // every page here needs a signed-in user
    public class PrintChecksController : Controller
    {
        private IPrintCheckRepository printCheckRepository;
        private IPrinterRepository printerRepository;

        public PrintChecksController(IPrintCheckRepository pcr, IPrinterRepository pr)
        {
            printCheckRepository = pcr;
            printerRepository = pr;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public IActionResult New()
        {
            // Only this user's printers appear in the dropdown
            ViewBag.Printers = printerRepository.GetAllForUser(UserId);
            return View();
        }

        public IActionResult History()
        {
            var checks = printCheckRepository.GetAllForUser(UserId);
            return View(checks);
        }

        public IActionResult Details(Guid id, bool saved = false)
        {
            // Ownership check on the server: null if it doesn't exist OR isn't this user's
            var check = printCheckRepository.GetForUser(id, UserId);
            if (check == null)
                return NotFound();

            var model = new PrintCheckDetailsViewModel
            {
                Check = check,
                Feedback = FeedbackParser.Parse(check.Feedback),
                JustSaved = saved
            };
            return View(model);
        }
    }
}