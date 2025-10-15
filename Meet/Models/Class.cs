namespace Meet.Models
{
    public class Class
    {
        public int ClassID { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public string ClassCode { get; set; } = string.Empty;
        public string? Subject { get; set; }
        public string? Room { get; set; }
        public int TeacherID { get; set; }
        public string? Description { get; set; }

        // Navigation Properties
        public User Teacher { get; set; } = null!;
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
        public ICollection<Message> Messages { get; set; } = new List<Message>();
        public ICollection<VideoCall> VideoCalls { get; set; } = new List<VideoCall>();
    }
}
