using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;

namespace OnlineCourseManagement.Application.Features.Courses.Query
{
    public class GetCourseByIdQuery : IRequest<CourseDto?>
    {
        public Guid Id { get; set; }
    }
}
