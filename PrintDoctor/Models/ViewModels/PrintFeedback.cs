namespace PrintDoctor.Models.ViewModels
{
    public class PrintFeedback
    {
        public string Defect { get; set; } = "";
        public string WhatICanSee { get; set; } = "";
        public string WhyItHappens { get; set; } = "";
        public List<string> Fixes { get; set; } = new();
        public string Confidence { get; set; } = "";
    }
}
