namespace Meet.Models
{
    public class Enrollment
    {
        public int EnrollmentID { get; set; }
        public int ClassID { get; set; }
        public int UserID { get; set; }
        public string Role { get; set; } = "Student";
        public DateTime EnrollmentDate { get; set; }
        public bool IsActive { get; set; }

        // Navigation Properties
        public Class Class { get; set; } = null!;
        public User User { get; set; } = null!;
    }
}
