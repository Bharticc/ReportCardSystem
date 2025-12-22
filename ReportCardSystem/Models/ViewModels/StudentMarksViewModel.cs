using System.ComponentModel.DataAnnotations.Schema;

namespace ReportCardSystem.Models.ViewModels
{
    public class StudentMarksViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public Dictionary<string, int> Marks { get; set; } // SubjectName → Marks
      
    }
}
