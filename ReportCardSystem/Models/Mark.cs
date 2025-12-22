using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReportCardSystem.Models
{
    public partial class Mark
    {
        [Key]
        public int MarkId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int SubjectId { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? MarksObtained { get; set; }

        [Required, StringLength(50)]
        public string ExamType { get; set; }

        public DateTime? ExamDate { get; set; }

        public DateTime? CreatedAt { get; set; }

        public virtual Student Student { get; set; }
        public virtual Subject Subject { get; set; }
    }
}
