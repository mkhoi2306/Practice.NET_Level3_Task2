using AutoMapper;
using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;
using OnlineCourseManagement.Domain.Common;
using OnlineCourseManagement.Domain.Entities;
using OnlineCourseManagement.Domain.Repositories;
using OnlineCourseManagement.Domain.Services;

namespace OnlineCourseManagement.Application.Features.Courses.Command
{
    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, CourseDto>
    {
        private readonly ICourseRepository _courseRepository;
        private readonly ILessonRepository _lessonRepository;
        private readonly IFileService _fileService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateCourseCommandHandler(
            ICourseRepository courseRepository,
            ILessonRepository lessonRepository,
            IFileService fileService,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _courseRepository = courseRepository;
            _lessonRepository = lessonRepository;
            _fileService = fileService;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CourseDto> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
        {
            var courseData = request.CourseData;

            // Upload thumbnail if provided
            string? thumbnailPath = null;
            if (courseData.ThumbnailFile != null && _fileService.IsValidImageFile(courseData.ThumbnailFile))
            {
                thumbnailPath = await _fileService.UploadFileAsync(courseData.ThumbnailFile, "course-thumbnails");
            }

            // Create course entity
            var course = new Course
            {
                Title = courseData.Title,
                Description = courseData.Description,
                Price = courseData.Price,
                Duration = courseData.Duration,
                Level = courseData.Level,
                ThumbnailPath = thumbnailPath,
                InstructorId = courseData.InstructorId,
                Status = Domain.Enums.CourseStatus.InActive // Default status
            };

            await _courseRepository.AddAsync(course);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Add lessons to course if provided
            if (courseData.LessonIds.Any())
            {
                var lessons = await _lessonRepository.FindAsync(l => courseData.LessonIds.Contains(l.Id));
                foreach (var lesson in lessons)
                {
                    lesson.CourseId = course.Id;
                    await _lessonRepository.UpdateAsync(lesson);
                }
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            // Return course with details
            var createdCourse = await _courseRepository.GetCourseWithAllDetailsAsync(course.Id);
            return _mapper.Map<CourseDto>(createdCourse);
        }
    }
}
