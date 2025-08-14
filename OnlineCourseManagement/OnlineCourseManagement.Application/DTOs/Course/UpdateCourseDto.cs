using Microsoft.AspNetCore.Http;
using OnlineCourseManagement.Domain.Enums;

namespace OnlineCourseManagement.Application.DTOs.Course
{
    public class UpdateCourseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public string Level { get; set; } = string.Empty;
        public IFormFile? ThumbnailFile { get; set; }
        public List<Guid> LessonIds { get; set; } = new List<Guid>();
    }

    public class UpdateCourseStatusDto
    {
        public Guid CourseId { get; set; }
        public CourseStatus Status { get; set; }
        public Guid InstructorId { get; set; }
    }

}
