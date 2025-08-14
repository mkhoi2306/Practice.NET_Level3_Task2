using Microsoft.AspNetCore.Http;

namespace OnlineCourseManagement.Application.DTOs.Lesson
{
    public class CreateLessonDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public IFormFile? VideoFile { get; set; }
        public IFormFile? DocumentFile { get; set; }
        public int Duration { get; set; }
        public Guid CourseId { get; set; }
    }
}
