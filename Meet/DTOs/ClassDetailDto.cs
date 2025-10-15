namespace Meet.DTOs
{

    public class ClassDetailDto
    {
        public int ClassID { get; set; }
        public string ClassName { get; set; } = string.Empty;
        public string ClassCode { get; set; } = string.Empty;
        public string? Subject { get; set; }
        public string? Room { get; set; }
        public string? Description { get; set; }

        public UserPublicDto Teacher { get; set; } = null!;
        public List<UserSimpleDto> Students { get; set; } = new List<UserSimpleDto>();
        public bool IsEnrolled { get; set; }

        public int MemberCount { get; set; }
    }
}
