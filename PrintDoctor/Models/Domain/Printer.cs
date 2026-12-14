using Microsoft.EntityFrameworkCore;

namespace PrintDoctor.Models.Domain
{
    public class Printer
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = "";      // owner
        public string Name { get; set; } = "";        // "My Ender"
        public string Model { get; set; } = "";       // "Model of printer"
        [Precision(3, 2)]   // e.g. 0.40
        public decimal NozzleSize { get; set; } = 0.4m;

        public ICollection<PrintCheck> PrintChecks { get; set; } = new List<PrintCheck>();
    }
}