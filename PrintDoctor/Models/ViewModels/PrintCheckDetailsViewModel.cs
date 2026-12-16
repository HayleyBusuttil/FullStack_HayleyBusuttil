using PrintDoctor.Models.Domain;

namespace PrintDoctor.Models.ViewModels
{
    public class PrintCheckDetailsViewModel
    {
        public PrintCheck Check { get; set; } = null!;
        public PrintFeedback? Feedback { get; set; }   // null if the AI text wasn't valid JSON
        public bool JustSaved { get; set; }            // show "Saved to your history" banner
    }
}