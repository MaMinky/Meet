namespace Meet.Models
{
    public class Assignment
    {
        public int AssignmentID { get; set; }
        public int ClassID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Instructions { get; set; }
        public DateTime? DueDate { get; set; }
        public int? MaxPoints { get; set; }
        public DateTime DatePosted { get; set; }

        // Navigation Property
        public Class Class { get; set; } = null!;
    }
}
