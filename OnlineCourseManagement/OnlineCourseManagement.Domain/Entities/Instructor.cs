using OnlineCourseManagement.Domain.Common;

namespace OnlineCourseManagement.Domain.Entities
{
    public class Instructor : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public string? ProfileImagePath { get; set; }
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
