using FluentValidation;
using OnlineCourseManagement.Application.DTOs.Course;

namespace OnlineCourseManagement.Application.Validators.Course
{
    public class CreateCourseDtoValidator : AbstractValidator<CreateCourseDto>
    {
        public CreateCourseDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required")
                .MaximumLength(2000).WithMessage("Description cannot exceed 2000 characters");

            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Price must be greater than or equal to 0");

            RuleFor(x => x.Duration)
                .GreaterThan(0).WithMessage("Duration must be greater than 0");

            RuleFor(x => x.Level)
                .NotEmpty().WithMessage("Level is required")
                .Must(x => new[] { "Beginner", "Intermediate", "Advanced" }.Contains(x))
                .WithMessage("Level must be Beginner, Intermediate, or Advanced");

            RuleFor(x => x.InstructorId)
                .NotEmpty().WithMessage("Instructor ID is required");

            RuleFor(x => x.ThumbnailFile)
                .Must(BeValidImageFile).WithMessage("Invalid image file format")
                .When(x => x.ThumbnailFile != null);
        }

        private bool BeValidImageFile(Microsoft.AspNetCore.Http.IFormFile? file)
        {
            if (file == null) return true;

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
            var extension = Path.GetExtension(file.FileName).ToLower();
            return allowedExtensions.Contains(extension) && file.ContentType.StartsWith("image/");
        }
    }
}
