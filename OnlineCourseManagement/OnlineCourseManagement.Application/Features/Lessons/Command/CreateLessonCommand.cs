using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;
using OnlineCourseManagement.Application.DTOs.Lesson;

namespace OnlineCourseManagement.Application.Features.Lessons.Command
{
    public class CreateLessonCommand : IRequest<LessonDto>
    {
        public CreateLessonDto LessonData { get; set; } = null!;
    }
}
