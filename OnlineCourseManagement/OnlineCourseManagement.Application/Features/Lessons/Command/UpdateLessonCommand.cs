using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;
using OnlineCourseManagement.Application.DTOs.Lesson;

namespace OnlineCourseManagement.Application.Features.Lessons.Command
{
    public class UpdateLessonCommand : IRequest<LessonDto>
    {
        public UpdateLessonDto LessonData { get; set; } = null!;
        public Guid InstructorId { get; set; }
    }
}
