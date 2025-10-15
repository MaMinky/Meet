using System.Net.Mail;

namespace Meet.Models
{
    public class Message
    {
        public int MessageID { get; set; }
        public int SenderID { get; set; }
        public int? ReceiverID { get; set; }
        public int? ClassID { get; set; }
        public string? Content { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsRead { get; set; }

        // Navigation Properties
        public User Sender { get; set; } = null!;
        public User? Receiver { get; set; }
        public Class? Class { get; set; }
        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
    }
}
