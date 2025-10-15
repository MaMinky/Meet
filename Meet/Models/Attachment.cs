namespace Meet.Models
{
    public class Attachment
    {
        public int AttachmentID { get; set; }
        public int MessageID { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public int? FileSizeKB { get; set; }
        public string? FileType { get; set; }

        // Navigation Property
        public Message Message { get; set; } = null!;
    }
}
