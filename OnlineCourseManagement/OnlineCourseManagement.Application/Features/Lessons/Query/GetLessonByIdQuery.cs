using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;

namespace OnlineCourseManagement.Application.Features.Lessons.Query
{
    public class GetLessonByIdQuery : IRequest<LessonDto?>
    {
        public Guid Id { get; set; }
    }
}
