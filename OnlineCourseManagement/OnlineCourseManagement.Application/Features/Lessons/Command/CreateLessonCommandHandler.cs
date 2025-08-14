using AutoMapper;
using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;
using OnlineCourseManagement.Domain.Common;
using OnlineCourseManagement.Domain.Entities;
using OnlineCourseManagement.Domain.Repositories;
using OnlineCourseManagement.Domain.Services;

namespace OnlineCourseManagement.Application.Features.Lessons.Command
{
    public class CreateLessonCommandHandler : IRequestHandler<CreateLessonCommand, LessonDto>
    {
        private readonly ILessonRepository _lessonRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IFileService _fileService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateLessonCommandHandler(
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

        public async Task<LessonDto> Handle(CreateLessonCommand request, CancellationToken cancellationToken)
        {
            var lessonData = request.LessonData;

            // Verify course exists
            var course = await _courseRepository.GetByIdAsync(lessonData.CourseId);
            if (course == null)
                throw new ArgumentException("Course not found");

            // Upload video file if provided
            string? videoPath = null;
            if (lessonData.VideoFile != null && _fileService.IsValidVideoFile(lessonData.VideoFile))
            {
                videoPath = await _fileService.UploadFileAsync(lessonData.VideoFile, "lesson-videos");
            }

            // Upload document file if provided
            string? documentPath = null;
            if (lessonData.DocumentFile != null && _fileService.IsValidDocumentFile(lessonData.DocumentFile))
            {
                documentPath = await _fileService.UploadFileAsync(lessonData.DocumentFile, "lesson-documents");
            }

            // Get next order number for this course
            var nextOrder = await _lessonRepository.GetNextOrderByCourseAsync(lessonData.CourseId);

            // Create lesson entity
            var lesson = new Lesson
            {
                Title = lessonData.Title,
                Content = lessonData.Content,
                VideoPath = videoPath,
                DocumentPath = documentPath,
                Duration = lessonData.Duration,
                CourseId = lessonData.CourseId,
                Order = nextOrder
            };

            await _lessonRepository.AddAsync(lesson);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Return lesson with course details
            var createdLesson = await _lessonRepository.GetLessonWithCourseAsync(lesson.Id);
            return _mapper.Map<LessonDto>(createdLesson);
        }
    }
}
