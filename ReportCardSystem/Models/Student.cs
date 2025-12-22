using System.ComponentModel.DataAnnotations;

namespace ReportCardSystem.Models
{
    public partial class Student
    {
        public Student()
        {
            Marks = new HashSet<Mark>();
            Users = new HashSet<User>();
        }

        [Key]
        public int StudentId { get; set; }

        [Required, StringLength(50)]
        public string RollNo { get; set; }

        [Required, StringLength(100)]
        public string FirstName { get; set; }

        [StringLength(100)]
        public string LastName { get; set; }

        [Required, StringLength(50)]
        public string Class { get; set; }

        [StringLength(10)]
        public string Section { get; set; }

        public DateTime? DOB { get; set; }

        [StringLength(255)]
        public string Email { get; set; }

        [StringLength(50)]
        public string ContactNo { get; set; }

        public string Address { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public virtual ICollection<Mark> Marks { get; set; }
        public virtual ICollection<User> Users { get; set; }
    }
}
