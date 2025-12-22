using System.ComponentModel.DataAnnotations;

namespace ReportCardSystem.Models
{
    public partial class Subject
    {
        public Subject()
        {
            Marks = new HashSet<Mark>();
        }

        [Key]
        public int SubjectId { get; set; }

        [Required, StringLength(50)]
        public string Code { get; set; }

        [Required, StringLength(200)]
        public string Name { get; set; }

        public int MaxMarks { get; set; }
        public int PassingMarks { get; set; }

        public DateTime? CreatedAt { get; set; }

        public virtual ICollection<Mark> Marks { get; set; }
    }
}
