using System.ComponentModel.DataAnnotations;

namespace HMSProject.Models   // ✅ must match your project namespace
{
    public class StudentLogin
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string StudentRollNo { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
