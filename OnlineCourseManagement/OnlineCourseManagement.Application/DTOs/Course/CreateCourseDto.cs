using Microsoft.AspNetCore.Http;

namespace OnlineCourseManagement.Application.DTOs.Course
{
    public class CreateCourseDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public string Level { get; set; } = string.Empty;
        public IFormFile? ThumbnailFile { get; set; }
        public Guid InstructorId { get; set; }
        public List<Guid> LessonIds { get; set; } = new List<Guid>();
    }
}
