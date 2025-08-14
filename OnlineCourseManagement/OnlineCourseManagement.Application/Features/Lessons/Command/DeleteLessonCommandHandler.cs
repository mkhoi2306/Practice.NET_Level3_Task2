using MediatR;
using OnlineCourseManagement.Domain.Common;
using OnlineCourseManagement.Domain.Repositories;
using OnlineCourseManagement.Domain.Services;

namespace OnlineCourseManagement.Application.Features.Lessons.Command
{
    public class DeleteLessonCommandHandler : IRequestHandler<DeleteLessonCommand, bool>
    {
        private readonly ILessonRepository _lessonRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IFileService _fileService;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteLessonCommandHandler(
            ILessonRepository lessonRepository,
            ICourseRepository courseRepository,
            IFileService fileService,
            IUnitOfWork unitOfWork)
        {
            _lessonRepository = lessonRepository;
            _courseRepository = courseRepository;
            _fileService = fileService;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteLessonCommand request, CancellationToken cancellationToken)
        {
            var lesson = await _lessonRepository.GetLessonWithCourseAsync(request.LessonId);
            if (lesson == null)
                return false;

            // Check if instructor can delete this lesson (through course ownership)
            if (!await _courseRepository.CanModifyCourseAsync(lesson.CourseId, request.InstructorId))
            {
                throw new UnauthorizedAccessException("You don't have permission to delete this lesson");
            }

            // Delete associated files
            if (!string.IsNullOrEmpty(lesson.VideoPath))
            {
                await _fileService.DeleteFileAsync(lesson.VideoPath);
            }
            if (!string.IsNullOrEmpty(lesson.DocumentPath))
            {
                await _fileService.DeleteFileAsync(lesson.DocumentPath);
            }

            await _lessonRepository.DeleteAsync(request.LessonId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
