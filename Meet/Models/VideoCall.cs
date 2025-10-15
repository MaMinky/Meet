using System.ComponentModel.DataAnnotations;

namespace Meet.Models
{
    public class VideoCall
    {
        [Key]
        public int CallID { get; set; }
        public int HostID { get; set; }
        public int? ClassID { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int? DurationSeconds { get; set; }
        public string? MeetingLink { get; set; }

        // Navigation Properties
        public User Host { get; set; } = null!;
        public Class? Class { get; set; }
    }
}
