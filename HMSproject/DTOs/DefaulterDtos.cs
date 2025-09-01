using Microsoft.AspNetCore.Http;
using System;

namespace HMSProject.DTOs
{
    // This DTO is used when CREATING a new defaulter from the form.
    public class CreateDefaulterDto
    {
        public int StudentId { get; set; }
        public string Reason { get; set; }
        public decimal Fine { get; set; }
        public DateTime? DueDate { get; set; }
        public IFormFile? ProofFile { get; set; }
    }

    // This DTO is used when DISPLAYING a list of existing defaulters.
    // This is the class that was incomplete before.
    public class DefaulterDto
    {
        public int Id { get; set; }
        public string Reason { get; set; }
        public decimal Fine { get; set; }
        public string Date { get; set; } // We convert the DateTime to a string for the frontend
        public int StudentId { get; set; }
        public string StudentName { get; set; }
    }
}