using System.ComponentModel.DataAnnotations;

namespace ReportCardSystem.Models
{
    public partial class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, StringLength(100)]
        public string Username { get; set; }

        [Required]
        public byte[] PasswordHash { get; set; }
        //public string Password { get; set; }

        [Required, StringLength(20)]
        public string Role { get; set; }

        public int? StudentId { get; set; }

        public DateTime? CreatedAt { get; set; }

        public virtual Student Student { get; set; }
    }
}
