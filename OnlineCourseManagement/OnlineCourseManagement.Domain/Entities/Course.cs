using OnlineCourseManagement.Domain.Common;
using OnlineCourseManagement.Domain.Enums;

namespace OnlineCourseManagement.Domain.Entities
{
    public class Course : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Duration { get; set; } // in hours
        public string Level { get; set; } = string.Empty; // Beginner, Intermediate, Advanced
        public string? ThumbnailPath { get; set; }
        public CourseStatus Status { get; set; } = CourseStatus.InActive;
        public Guid InstructorId { get; set; }

        public virtual Instructor Instructor { get; set; } = null!;
        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        public bool CanBeDeleted() => Status == CourseStatus.InActive;
        public bool CanBeModifiedBy(Guid instructorId) => InstructorId == instructorId;
    }
}
