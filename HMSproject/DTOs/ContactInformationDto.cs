using System.ComponentModel.DataAnnotations;

namespace HMSProject.DTOs
{
    public class ContactInformationDto
    {
        // Id is optional for POST, but required for GET/Update/Delete
        public int Id { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "Job Role cannot exceed 50 characters.")]
        public string JobRole { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; }
        [Required]
        [Phone(ErrorMessage = "Invalid Contact Number.")]
        [StringLength(20, ErrorMessage = "Contact Number cannot exceed 20 characters.")]
        public string ContactNo { get; set; }
    }
}