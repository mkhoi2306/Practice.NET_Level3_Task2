using OnlineCourseManagement.Domain.Common;
using OnlineCourseManagement.Domain.Entities;
using OnlineCourseManagement.Domain.Enums;

namespace OnlineCourseManagement.Domain.Repositories
{
    public interface ICourseRepository : IGenericRepository<Course>
    {
        Task<Course?> GetCourseWithLessonsAsync(Guid id);
        Task<Course?> GetCourseWithInstructorAsync(Guid id);
        Task<Course?> GetCourseWithAllDetailsAsync(Guid id);
        Task<IEnumerable<Course>> GetCoursesByInstructorAsync(Guid instructorId);
        Task<IEnumerable<Course>> GetAvailableCoursesAsync();
        Task<IEnumerable<Course>> SearchCoursesByTitleAsync(string title, int page = 1, int pageSize = 10);
        Task<IEnumerable<Course>> GetCoursesByStatusAsync(CourseStatus status);
        Task<bool> CanDeleteCourseAsync(Guid courseId);
        Task<bool> CanModifyCourseAsync(Guid courseId, Guid instructorId);
    }
}
