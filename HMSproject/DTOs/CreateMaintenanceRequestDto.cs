using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HMSProject.DTOs
{
    public class CreateMaintenanceRequestDto
    {
        [Required]
        [StringLength(200, ErrorMessage = "Subject cannot exceed 200 characters.")]
        public string Subject { get; set; }

        [Required]
        public DateTime TicketDate { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Type cannot exceed 50 characters.")]
        public string Type { get; set; }

        [Required]
        [StringLength(20, ErrorMessage = "Room Number cannot exceed 20 characters.")]
        public string RoomNumber { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; }

        [Required]
        [Phone(ErrorMessage = "Invalid Contact Number.")]
        [StringLength(20, ErrorMessage = "Contact Number cannot exceed 20 characters.")]
        public string ContactNumber { get; set; }

        [Required]
        public string Description { get; set; }

        public List<string> Attachments { get; set; }

        // ✅ NEW FIELD
        [StringLength(100, ErrorMessage = "Helpdesk Contact cannot exceed 100 characters.")]
        public string HelpdeskContact { get; set; }

        // New field for status
        [StringLength(20, ErrorMessage = "Status cannot exceed 20 characters.")]
        public string Status { get; set; } // Optional, defaults to "Pending" in model

    }
}