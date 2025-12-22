using System.ComponentModel.DataAnnotations;

namespace ReportCardSystem.Models.ViewModels
{
    public class StudentLoginViewModel
    {
        [Required(ErrorMessage = "Roll No is required")]
        public string RollNo { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
