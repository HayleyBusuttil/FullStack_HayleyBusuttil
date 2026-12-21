using System.ComponentModel.DataAnnotations;

namespace PrintDoctor.Models.ViewModels
{
    public class EditPrinterRequest
    {
        public Guid Id { get; set; }

        [Required, StringLength(50)]
        public string Name { get; set; } = "";

        [Required, StringLength(100)]
        public string Model { get; set; } = "";

        [Range(0.1, 1.2)]
        public decimal NozzleSize { get; set; }
    }
}