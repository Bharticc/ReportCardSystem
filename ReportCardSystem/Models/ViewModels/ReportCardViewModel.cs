namespace ReportCardSystem.Models.ViewModels
{
    public class ReportCardViewModel
    {
        public string RollNo { get; set; }   // ✅ use RollNumber
        public string StudentName { get; set; }

        public Dictionary<string, decimal> SubjectMarks { get; set; } = new();

        public decimal TotalMarks { get; set; }
        public double Percentage { get; set; }
        public string Grade { get; set; }
        public string ResultStatus { get; set; }
        public int StudentId { get; internal set; }
    }
}
