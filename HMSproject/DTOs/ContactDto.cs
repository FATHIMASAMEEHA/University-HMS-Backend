using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace HMSProject.DTOs
{
    public class ContactDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string BloodGroup { get; set; }
        public string ContactNo { get; set; }
        public string EmergencyContact { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string District { get; set; }
        public string PinCode { get; set; }
        public string EmployeeId { get; set; }
        public string JobRole { get; set; }
    }
}
