using System.ComponentModel.DataAnnotations;

namespace HMSProject.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string ContactNumber { get; set; } = string.Empty;

        [Required]
        public string EmergencyContactNumber { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string AddressLine1 { get; set; } = string.Empty;

        [Required]
        public string District { get; set; } = string.Empty;

        [Required]
        public string Province { get; set; } = string.Empty;

        // NEW
        [Required]
        public string Hostel { get; set; } = string.Empty;

        // NEW
        [Required]
        public string RoomNumber { get; set; } = string.Empty;

        public string? InstitutionalIdNumber { get; set; }
        public string? FacultyName { get; set; }
        public string? CourseName { get; set; }
        public string? InstitutionalIdFilePath { get; set; }
    }
}