using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrintDoctor.Models.Domain;
using PrintDoctor.Models.ViewModels;
using PrintDoctor.Repositories;
using System.Security.Claims;

namespace PrintDoctor.Controllers
{
    [Authorize]
    public class PrintersController : Controller
    {
        private IPrinterRepository printerRepository;

        public PrintersController(IPrinterRepository pr)
        {
            printerRepository = pr;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public IActionResult List()
        {
            return View(printerRepository.GetAllForUser(UserId));
        }

        // Add
        [HttpGet]
        public IActionResult Add()
        {
            return View(new AddPrinterRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(AddPrinterRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);   // show validation messages

            printerRepository.Add(new Printer
            {
                UserId = UserId,        // owner = signed-in user
                Name = request.Name,
                Model = request.Model,
                NozzleSize = request.NozzleSize
            });
            return RedirectToAction("List");
        }

        // Edit
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var printer = printerRepository.GetForUser(id, UserId);
            if (printer == null)
                return NotFound();      // doesn't exist or isn't yours

            return View(new EditPrinterRequest
            {
                Id = printer.Id,
                Name = printer.Name,
                Model = printer.Model,
                NozzleSize = printer.NozzleSize
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EditPrinterRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var updated = printerRepository.Update(new Printer
            {
                Id = request.Id,
                Name = request.Name,
                Model = request.Model,
                NozzleSize = request.NozzleSize
            }, UserId);

            if (updated == null)
                return NotFound();

            return RedirectToAction("List");
        }

        // Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var deleted = printerRepository.Delete(id, UserId);
            if (deleted == null)
                return NotFound();

            return RedirectToAction("List");
        }
    }
}