// File: HMSProject/Models/Defaulter.cs

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HMSProject.Models
{
    public class Defaulter
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Reason { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")] // Good for money values
        public decimal Fine { get; set; }

        public DateTime Date { get; set; } = DateTime.UtcNow;

        public DateTime? DueDate { get; set; }

        public string? ProofFilePath { get; set; }

        // This creates the relationship to the Student table
        public int StudentId { get; set; }
        public Student Student { get; set; }
    }
}