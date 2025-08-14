using MediatR;

namespace OnlineCourseManagement.Application.Features.Lessons.Command
{
    public class DeleteLessonCommand : IRequest<bool>
    {
        public Guid LessonId { get; set; }
        public Guid InstructorId { get; set; }
    }
}
