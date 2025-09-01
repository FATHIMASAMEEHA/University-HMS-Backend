using System;

namespace HMSProject.Models
{
    public class Notification
    {
    public int Id { get; set; }
    public string Topic { get; set; }
    public DateTime Date { get; set; }
    public string Time { get; set; }
    public string Place { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
}
