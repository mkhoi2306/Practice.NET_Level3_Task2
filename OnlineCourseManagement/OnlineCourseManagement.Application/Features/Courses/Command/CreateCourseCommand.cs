using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;

namespace OnlineCourseManagement.Application.Features.Courses.Command
{
    public class CreateCourseCommand : IRequest<CourseDto>
    {
        public CreateCourseDto CourseData { get; set; } = null!;
    }
}
