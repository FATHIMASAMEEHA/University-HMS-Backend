namespace HMSProject.Models
{
    public class Hostel
    {
        public int Id { get; set; }  // Auto-generated ID for the hostel
        public string Name { get; set; } = string.Empty;
        public int Occupancy { get; set; }  // Percentage (0-100)
        public string Color { get; set; } = "#4ade80";  // Default color
    }
}
