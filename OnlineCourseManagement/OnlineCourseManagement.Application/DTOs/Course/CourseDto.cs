using OnlineCourseManagement.Application.DTOs.Common;
using OnlineCourseManagement.Domain.Enums;

namespace OnlineCourseManagement.Application.DTOs.Course
{
    public class CourseDto : BaseDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public string Level { get; set; } = string.Empty;
        public string? ThumbnailPath { get; set; }
        public CourseStatus Status { get; set; }
        public Guid InstructorId { get; set; }
        public string InstructorName { get; set; } = string.Empty;
        public List<LessonDto> Lessons { get; set; } = new List<LessonDto>();
        public int TotalLessons { get; set; }
        public int EnrolledStudents { get; set; }
    }

    public class LessonDto : BaseDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? VideoPath { get; set; }
        public string? DocumentPath { get; set; }
        public int Duration { get; set; }
        public int Order { get; set; }
        public Guid CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
    }

}
