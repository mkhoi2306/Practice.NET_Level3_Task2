using AutoMapper;
using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;
using OnlineCourseManagement.Domain.Common;
using OnlineCourseManagement.Domain.Repositories;
using OnlineCourseManagement.Domain.Services;

namespace OnlineCourseManagement.Application.Features.Courses.Command
{
    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, CourseDto>
    {
        private readonly ICourseRepository _courseRepository;
        private readonly ILessonRepository _lessonRepository;
        private readonly IFileService _fileService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateCourseCommandHandler(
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

        public async Task<CourseDto> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
        {
            var courseData = request.CourseData;

            // Check if instructor can modify this course
            if (!await _courseRepository.CanModifyCourseAsync(courseData.Id, request.InstructorId))
            {
                throw new UnauthorizedAccessException("You don't have permission to modify this course");
            }

            var course = await _courseRepository.GetByIdAsync(courseData.Id);
            if (course == null)
                throw new ArgumentException("Course not found");

            // Handle thumbnail upload
            string? newThumbnailPath = course.ThumbnailPath;
            if (courseData.ThumbnailFile != null && _fileService.IsValidImageFile(courseData.ThumbnailFile))
            {
                // Delete old thumbnail if exists
                if (!string.IsNullOrEmpty(course.ThumbnailPath))
                {
                    await _fileService.DeleteFileAsync(course.ThumbnailPath);
                }

                newThumbnailPath = await _fileService.UploadFileAsync(courseData.ThumbnailFile, "course-thumbnails");
            }

            // Update course properties
            course.Title = courseData.Title;
            course.Description = courseData.Description;
            course.Price = courseData.Price;
            course.Duration = courseData.Duration;
            course.Level = courseData.Level;
            course.ThumbnailPath = newThumbnailPath;

            await _courseRepository.UpdateAsync(course);

            // Update lessons if provided
            if (courseData.LessonIds.Any())
            {
                // Remove current lessons from course
                var currentLessons = await _lessonRepository.GetLessonsByCourseAsync(course.Id);
                foreach (var lesson in currentLessons)
                {
                    lesson.CourseId = Guid.Empty; // Unassign from course
                    await _lessonRepository.UpdateAsync(lesson);
                }

                // Add new lessons
                var newLessons = await _lessonRepository.FindAsync(l => courseData.LessonIds.Contains(l.Id));
                foreach (var lesson in newLessons)
                {
                    lesson.CourseId = course.Id;
                    await _lessonRepository.UpdateAsync(lesson);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var updatedCourse = await _courseRepository.GetCourseWithAllDetailsAsync(course.Id);
            return _mapper.Map<CourseDto>(updatedCourse);
        }
    }
}
