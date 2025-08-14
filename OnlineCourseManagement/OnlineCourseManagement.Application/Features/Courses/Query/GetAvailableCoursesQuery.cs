using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;

namespace OnlineCourseManagement.Application.Features.Courses.Query
{
    public class GetAvailableCoursesQuery : IRequest<IEnumerable<CourseDto>>
    {
    }
}
