using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;

namespace OnlineCourseManagement.Application.Features.Lessons.Query
{
    public class GetLessonsByCourseQuery : IRequest<IEnumerable<LessonDto>>
    {
        public Guid CourseId { get; set; }
    }
}
