using MediatR;

namespace OnlineCourseManagement.Application.Features.Courses.Command
{
    public class DeleteCourseCommand : IRequest<bool>
    {
        public Guid CourseId { get; set; }
        public Guid InstructorId { get; set; }
    }
}
