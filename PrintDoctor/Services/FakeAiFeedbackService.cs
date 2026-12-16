namespace PrintDoctor.Services
{
    public class FakeAiFeedbackService : IAiFeedbackService
    {
        public Task<string> AnalyseAsync(string imagePath, string? filament, string? printerInfo)
        {
            var json = """
        {
          "defect": "Stringing",
          "whatICanSee": "Thin strands of plastic between the towers.",
          "whyItHappens": "Molten filament oozes from the nozzle during travel moves.",
          "fixes": ["Lower nozzle temperature by 5-10 °C", "Increase retraction distance to 5 mm"],
          "confidence": "Medium"
        }
        """;
            return Task.FromResult(json);
        }
    }
}