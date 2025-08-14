using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;

namespace OnlineCourseManagement.Application.Features.Lessons.Query
{
    public class SearchLessonsQuery : IRequest<IEnumerable<LessonDto>>
    {
        public string Title { get; set; } = string.Empty;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
