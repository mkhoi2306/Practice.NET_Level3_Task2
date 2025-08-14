using MediatR;
using OnlineCourseManagement.Domain.Common;
using OnlineCourseManagement.Domain.Repositories;
using OnlineCourseManagement.Domain.Services;

namespace OnlineCourseManagement.Application.Features.Courses.Command
{
    public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand, bool>
    {
        private readonly ICourseRepository _courseRepository;
        private readonly ILessonRepository _lessonRepository;
        private readonly IFileService _fileService;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCourseCommandHandler(
            ICourseRepository courseRepository,
            ILessonRepository lessonRepository,
            IFileService fileService,
            IUnitOfWork unitOfWork)
        {
            _courseRepository = courseRepository;
            _lessonRepository = lessonRepository;
            _fileService = fileService;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
        {
            // Check if instructor can delete this course
            if (!await _courseRepository.CanModifyCourseAsync(request.CourseId, request.InstructorId))
            {
                throw new UnauthorizedAccessException("You don't have permission to delete this course");
            }

            // Check if course can be deleted (must be InActive)
            if (!await _courseRepository.CanDeleteCourseAsync(request.CourseId))
            {
                throw new InvalidOperationException("Only inactive courses can be deleted");
            }

            var course = await _courseRepository.GetCourseWithLessonsAsync(request.CourseId);
            if (course == null)
                return false;

            // Delete associated files
            if (!string.IsNullOrEmpty(course.ThumbnailPath))
            {
                await _fileService.DeleteFileAsync(course.ThumbnailPath);
            }

            // Delete lesson files
            foreach (var lesson in course.Lessons)
            {
                if (!string.IsNullOrEmpty(lesson.VideoPath))
                {
                    await _fileService.DeleteFileAsync(lesson.VideoPath);
                }
                if (!string.IsNullOrEmpty(lesson.DocumentPath))
                {
                    await _fileService.DeleteFileAsync(lesson.DocumentPath);
                }
                await _lessonRepository.DeleteAsync(lesson.Id);
            }

            await _courseRepository.DeleteAsync(request.CourseId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
