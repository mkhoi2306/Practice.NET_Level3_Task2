using AutoMapper;
using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;
using OnlineCourseManagement.Domain.Common;
using OnlineCourseManagement.Domain.Repositories;
using OnlineCourseManagement.Domain.Services;

namespace OnlineCourseManagement.Application.Features.Lessons.Command
{
    public class UpdateLessonCommandHandler : IRequestHandler<UpdateLessonCommand, LessonDto>
    {
        private readonly ILessonRepository _lessonRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IFileService _fileService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateLessonCommandHandler(
            ILessonRepository lessonRepository,
            ICourseRepository courseRepository,
            IFileService fileService,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _lessonRepository = lessonRepository;
            _courseRepository = courseRepository;
            _fileService = fileService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<LessonDto> Handle(UpdateLessonCommand request, CancellationToken cancellationToken)
        {
            var lessonData = request.LessonData;

            var lesson = await _lessonRepository.GetLessonWithCourseAsync(lessonData.Id);
            if (lesson == null)
                throw new ArgumentException("Lesson not found");

            // Check if instructor can modify this lesson (through course ownership)
            if (!await _courseRepository.CanModifyCourseAsync(lesson.CourseId, request.InstructorId))
            {
                throw new UnauthorizedAccessException("You don't have permission to modify this lesson");
            }

            // Handle video upload
            string? newVideoPath = lesson.VideoPath;
            if (lessonData.VideoFile != null && _fileService.IsValidVideoFile(lessonData.VideoFile))
            {
                // Delete old video if exists
                if (!string.IsNullOrEmpty(lesson.VideoPath))
                {
                    await _fileService.DeleteFileAsync(lesson.VideoPath);
                }

                newVideoPath = await _fileService.UploadFileAsync(lessonData.VideoFile, "lesson-videos");
            }

            // Handle document upload
            string? newDocumentPath = lesson.DocumentPath;
            if (lessonData.DocumentFile != null && _fileService.IsValidDocumentFile(lessonData.DocumentFile))
            {
                // Delete old document if exists
                if (!string.IsNullOrEmpty(lesson.DocumentPath))
                {
                    await _fileService.DeleteFileAsync(lesson.DocumentPath);
                }

                newDocumentPath = await _fileService.UploadFileAsync(lessonData.DocumentFile, "lesson-documents");
            }

            // Update lesson properties
            lesson.Title = lessonData.Title;
            lesson.Content = lessonData.Content;
            lesson.VideoPath = newVideoPath;
            lesson.DocumentPath = newDocumentPath;
            lesson.Duration = lessonData.Duration;
            lesson.Order = lessonData.Order;

            await _lessonRepository.UpdateAsync(lesson);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var updatedLesson = await _lessonRepository.GetLessonWithCourseAsync(lesson.Id);
            return _mapper.Map<LessonDto>(updatedLesson);
        }
    }
}
