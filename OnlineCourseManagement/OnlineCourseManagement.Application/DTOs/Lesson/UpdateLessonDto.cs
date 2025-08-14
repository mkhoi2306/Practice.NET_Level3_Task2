using Microsoft.AspNetCore.Http;

namespace OnlineCourseManagement.Application.DTOs.Lesson
{
    public class UpdateLessonDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public IFormFile? VideoFile { get; set; }
        public IFormFile? DocumentFile { get; set; }
        public int Duration { get; set; }
        public int Order { get; set; }
    }
}
