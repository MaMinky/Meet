using System.Security.Claims;

namespace Meet.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty; // Lưu trữ hash mật khẩu
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime DateCreated { get; set; }

        // Navigation Properties (Quan hệ)
        public ICollection<Class> ClassesTaught { get; set; } = new List<Class>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<Message> SentMessages { get; set; } = new List<Message>();
        public ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();
        public ICollection<VideoCall> HostedCalls { get; set; } = new List<VideoCall>();
        public ICollection<Friendship> Friendships1 { get; set; } = new List<Friendship>();
        public ICollection<Friendship> Friendships2 { get; set; } = new List<Friendship>();
    }
}
