using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;

namespace OnlineCourseManagement.Application.Features.Courses.Query
{
    public class GetCoursesByInstructorQuery : IRequest<IEnumerable<CourseDto>>
    {
        public Guid InstructorId { get; set; }
    }
}
