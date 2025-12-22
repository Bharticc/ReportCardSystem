namespace ReportCardSystem.Models.ViewModels
{
    public class ClassPerformanceViewModel
    {
        public string Name { get; set; }
        public double AveragePercentage { get; set; }
        public int PassCount { get; set; }
        public int FailCount { get; set; }
        public List<ReportCardViewModel> StudentReports { get; set; } = new();
    }

}
