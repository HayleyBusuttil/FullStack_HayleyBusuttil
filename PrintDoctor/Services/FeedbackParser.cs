using System.Text.Json;
using PrintDoctor.Models.ViewModels;

namespace PrintDoctor.Services
{
    public static class FeedbackParser
    {
        public static PrintFeedback? Parse(string feedback)
        {
            var text = feedback.Trim();
            var start = text.IndexOf('{');
            var end = text.LastIndexOf('}');
            if (start < 0 || end <= start) return null;

            try
            {
                return JsonSerializer.Deserialize<PrintFeedback>(
                    text.Substring(start, end - start + 1),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (JsonException)
            {
                return null;   // page will show the raw text instead
            }
        }
    }
}