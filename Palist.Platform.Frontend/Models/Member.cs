namespace Palist.Platform.Frontend.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public int GraduationYear { get; set; }
        public string University { get; set; } = string.Empty;
        public string CurrentJobStatus { get; set; } = string.Empty;
        public string ShortBio { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
