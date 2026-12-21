using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PrintDoctor.Models.Domain;
using PrintDoctor.Repositories;
using PrintDoctor.Services;
using System.Security.Claims;

namespace PrintDoctor.Controllers
{
    [Route("api/analyse")]
    [ApiController]
    [Authorize]   // no valid session cookie -> 401
    public class AnalyseController : ControllerBase
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private static readonly string[] AllowedTypes = { "image/jpeg", "image/png", "image/webp" };
        private const long MaxBytes = 5 * 1024 * 1024; // 5 MB

        private IImageRepository imageRepository;
        private IAiFeedbackService aiService;
        private IPrintCheckRepository printCheckRepository;
        private IPrinterRepository printerRepository;

        public AnalyseController(IImageRepository ir, IAiFeedbackService ai,
                                 IPrintCheckRepository pcr, IPrinterRepository pr)
        {
            imageRepository = ir;
            aiService = ai;
            printCheckRepository = pcr;
            printerRepository = pr;
        }

        [HttpPost]
        public async Task<IActionResult> Analyse(IFormFile? file,
                                                 [FromForm] string? filament,
                                                 [FromForm] Guid? printerId)
        {
            // 1. Validate BEFORE calling Cloudinary or Codex
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "No image was uploaded." });

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension) || !AllowedTypes.Contains(file.ContentType))
                return BadRequest(new { error = $"Unsupported file type '{extension}'. Use JPG, PNG or WEBP." });

            if (file.Length > MaxBytes)
                return BadRequest(new { error = "The image is larger than 5 MB." });

            // 2. Who is signed in? (comes from the session cookie)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            // 3. Optional printer - must belong to this user (ownership check)
            Printer? printer = null;
            if (printerId != null)
            {
                printer = printerRepository.GetForUser(printerId.Value, userId);
                if (printer == null)
                    return BadRequest(new { error = "That printer does not belong to your account." });
            }
            var printerInfo = printer == null ? null : $"{printer.Model}, {printer.NozzleSize} mm nozzle";

            // 4. Upload once to Cloudinary
            var image = imageRepository.Upload(file);
            if (image == null)
                return StatusCode(503, new { error = "Cloudinary is unavailable. Please try again later." });

            // 5. Ask the AI (Codex needs a file on disk)
            var tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + extension);
            string feedback;
            try
            {
                using (var stream = System.IO.File.Create(tempPath))
                    await file.CopyToAsync(stream);

                feedback = await aiService.AnalyseAsync(tempPath, filament, printerInfo);
            }
            catch (AiUnavailableException ex)
            {
                return StatusCode(503, new { error = $"Codex CLI is unavailable: {ex.Message}" });
            }
            finally
            {
                System.IO.File.Delete(tempPath);
            }

            // 6. Read the defect name, then save for this user
            var parsed = FeedbackParser.Parse(feedback);

            var check = printCheckRepository.Add(new PrintCheck
            {
                UserId = userId,
                PrinterId = printer?.Id,
                CreatedAt = DateTime.UtcNow,
                ImagePublicId = image.PublicId,
                ImageUrl = image.Url,
                Filament = filament,
                Defect = parsed?.Defect,
                Feedback = feedback
            });

            // 7. 200 OK with the feedback
            return Ok(new { id = check.Id, imageUrl = check.ImageUrl, defect = check.Defect, feedback });
        }
    }
}