using Meet.Data;
using Meet.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Meet.Controllers
{
    [ApiController]
    [Route("api/classes")]
    [Authorize]
    public class ClassApiController : ControllerBase
    {
        private readonly MeetDbContext _context;
        private int GetCurrentUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        // GET /api/classes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ClassDetailDto>> GetClassDetails(int id)
        {
            int currentUserId = GetCurrentUserId();

            var classItem = await _context.Classes
                .Where(c => c.ClassID == id)
                .Select(c => new ClassDetailDto
                {
                    ClassID = c.ClassID,
                    ClassName = c.ClassName,
                    ClassCode = c.ClassCode,
                    Subject = c.Subject,
                    Room = c.Room,
                    Description = c.Description,

                    Teacher = new UserPublicDto
                    {
                        UserID = c.Teacher.UserID,
                        Email = c.Teacher.Email,
                        FullName = c.Teacher.FullName,
                        DateCreated = c.Teacher.DateCreated
                    },

                    Students = c.Enrollments
                                .Where(e => e.IsActive && e.Role == "Student")
                                .Select(e => new UserSimpleDto
                                {
                                    FullName = e.User.FullName ?? string.Empty,
                                    Email = e.User.Email
                                })
                                .ToList(),

                    IsEnrolled = c.Enrollments.Any(e => e.UserID == currentUserId && e.IsActive)
                })
                .FirstOrDefaultAsync();

            if (classItem == null)
            {
                return NotFound(new { message = "Không tìm thấy lớp học này." });
            }

            return Ok(classItem);
        }
    }
}