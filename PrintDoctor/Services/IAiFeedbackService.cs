namespace PrintDoctor.Services
{
    public interface IAiFeedbackService
    {// Throws AiUnavailableException if the AI can't be reached
        Task<string> AnalyseAsync(string imagePath, string? filament, string? printerInfo);
    }

    public class AiUnavailableException : Exception
    {
        public AiUnavailableException(string message) : base(message) { }
    }
}