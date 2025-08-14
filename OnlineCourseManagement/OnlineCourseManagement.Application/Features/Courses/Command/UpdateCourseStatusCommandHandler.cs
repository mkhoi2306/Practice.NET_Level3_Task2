using MediatR;
using OnlineCourseManagement.Domain.Common;
using OnlineCourseManagement.Domain.Repositories;

namespace OnlineCourseManagement.Application.Features.Courses.Command
{
    public class UpdateCourseStatusCommandHandler : IRequestHandler<UpdateCourseStatusCommand, bool>
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCourseStatusCommandHandler(ICourseRepository courseRepository, IUnitOfWork unitOfWork)
        {
            _courseRepository = courseRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UpdateCourseStatusCommand request, CancellationToken cancellationToken)
        {
            var statusData = request.StatusData;

            // Check if instructor can modify this course
            if (!await _courseRepository.CanModifyCourseAsync(statusData.CourseId, statusData.InstructorId))
            {
                throw new UnauthorizedAccessException("You don't have permission to modify this course");
            }

            var course = await _courseRepository.GetByIdAsync(statusData.CourseId);
            if (course == null)
                return false;

            course.Status = statusData.Status;
            await _courseRepository.UpdateAsync(course);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
