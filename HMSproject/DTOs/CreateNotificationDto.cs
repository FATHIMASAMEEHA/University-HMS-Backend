using System;

namespace HMSProject.DTOs
{
    public class CreateNotificationDto
    {
        public string Topic { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string Place { get; set; }
    }
}
