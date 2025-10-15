using System.ComponentModel.DataAnnotations;

namespace Meet.DTOs
{
    public class ClassCreateDto
    {
        [Required]
        public string ClassName { get; set; } = string.Empty;

        public string? Subject { get; set; }
        public string? Room { get; set; }
        public string? Description { get; set; }
    }
}
