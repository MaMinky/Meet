namespace Meet.DTOs
{
    public class UserPublicDto
    {
        public int UserID { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
