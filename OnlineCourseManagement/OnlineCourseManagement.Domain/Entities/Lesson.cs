using OnlineCourseManagement.Domain.Common;

namespace OnlineCourseManagement.Domain.Entities
{
    public class Lesson : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? VideoPath { get; set; }
        public string? DocumentPath { get; set; }
        public int Duration { get; set; } // in minutes
        public int Order { get; set; }
        public Guid CourseId { get; set; }

        public virtual Course Course { get; set; } = null!;
    }
}
