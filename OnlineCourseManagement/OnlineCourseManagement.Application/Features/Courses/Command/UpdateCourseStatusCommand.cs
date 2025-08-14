using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;

namespace OnlineCourseManagement.Application.Features.Courses.Command
{
    public class UpdateCourseStatusCommand : IRequest<bool>
    {
        public UpdateCourseStatusDto StatusData { get; set; } = null!;
    }
}
