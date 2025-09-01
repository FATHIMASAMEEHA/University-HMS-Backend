using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HMSProject.Models
{
    public class MaintenanceRequest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Subject { get; set; }


        [Required]
        public DateTime TicketDate { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; } // e.g., Plumbing, Electrical, HVAC, General, Emergency

        [Required]
        [StringLength(20)]
        public string RoomNumber { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [Phone]
        [StringLength(20)]
        public string ContactNumber { get; set; }

        [Required]
        public string Description { get; set; }

        public string Attachments { get; set; }

        // ✅ NEW FIELD
        [StringLength(100)]
        public string HelpdeskContact { get; set; }

        // New field for status
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Default to Pending

    }
}