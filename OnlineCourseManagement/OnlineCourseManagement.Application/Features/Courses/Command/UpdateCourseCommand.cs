using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;

namespace OnlineCourseManagement.Application.Features.Courses.Command
{
    public class UpdateCourseCommand : IRequest<CourseDto>
    {
        public UpdateCourseDto CourseData { get; set; } = null!;
        public Guid InstructorId { get; set; }
    }
}
