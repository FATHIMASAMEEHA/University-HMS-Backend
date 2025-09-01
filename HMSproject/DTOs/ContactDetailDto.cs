namespace HMSProject.DTOs
{
    public class CreateContactDetailDto
    {
        public string Name { get; set; }
        public string JobRole { get; set; }
        public string Email { get; set; }
        public string ContactNo { get; set; }
    }

    public class ContactDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string JobRole { get; set; }
        public string Email { get; set; }
        public string ContactNo { get; set; }
    }
}
