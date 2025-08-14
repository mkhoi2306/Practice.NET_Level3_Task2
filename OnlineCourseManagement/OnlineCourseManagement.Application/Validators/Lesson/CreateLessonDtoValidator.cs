using FluentValidation;
using OnlineCourseManagement.Application.DTOs.Lesson;

namespace OnlineCourseManagement.Application.Validators.Lesson
{
    public class CreateLessonDtoValidator : AbstractValidator<CreateLessonDto>
    {
        public CreateLessonDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Content is required")
                .MaximumLength(5000).WithMessage("Content cannot exceed 5000 characters");

            RuleFor(x => x.Duration)
                .GreaterThan(0).WithMessage("Duration must be greater than 0");

            RuleFor(x => x.CourseId)
                .NotEmpty().WithMessage("Course ID is required");

            RuleFor(x => x.VideoFile)
                .Must(BeValidVideoFile).WithMessage("Invalid video file format")
                .When(x => x.VideoFile != null);

            RuleFor(x => x.DocumentFile)
                .Must(BeValidDocumentFile).WithMessage("Invalid document file format")
                .When(x => x.DocumentFile != null);
        }

        private bool BeValidVideoFile(Microsoft.AspNetCore.Http.IFormFile? file)
        {
            if (file == null) return true;

            var allowedExtensions = new[] { ".mp4", ".avi", ".mov", ".wmv", ".mkv", ".flv" };
            var extension = Path.GetExtension(file.FileName).ToLower();
            return allowedExtensions.Contains(extension) && file.ContentType.StartsWith("video/");
        }

        private bool BeValidDocumentFile(Microsoft.AspNetCore.Http.IFormFile? file)
        {
            if (file == null) return true;

            var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".txt", ".rtf" };
            var extension = Path.GetExtension(file.FileName).ToLower();
            return allowedExtensions.Contains(extension);
        }
    }
}
