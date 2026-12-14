using System.Reflection;

namespace PrintDoctor.Models.Domain
{
    public class PrintCheck
    {
        public Guid Id { get; set; }
        public Guid? PrinterId { get; set; }   // nullable, so a printer is optional
        public Printer? Printer { get; set; }
        public string UserId { get; set; } = "";          // owner (Identity user id)
        public DateTime CreatedAt { get; set; }
        public string ImagePublicId { get; set; } = "";   // Cloudinary reference
        public string ImageUrl { get; set; } = "";
        public string? Filament { get; set; }             // PLA, PETG...
        public string? Defect { get; set; }               // e.g. "Stringing"
        public string Feedback { get; set; } = "";        // AI feedback (JSON text)
    }
}
