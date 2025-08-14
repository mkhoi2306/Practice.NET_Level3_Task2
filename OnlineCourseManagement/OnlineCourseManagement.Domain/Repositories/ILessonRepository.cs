using OnlineCourseManagement.Domain.Common;
using OnlineCourseManagement.Domain.Entities;

namespace OnlineCourseManagement.Domain.Repositories
{
    public interface ILessonRepository : IGenericRepository<Lesson>
    {
        Task<IEnumerable<Lesson>> GetLessonsByCourseAsync(Guid courseId);
        Task<Lesson?> GetLessonWithCourseAsync(Guid id);
        Task<IEnumerable<Lesson>> SearchLessonsByTitleAsync(string title, int page = 1, int pageSize = 10);
        Task<IEnumerable<Lesson>> GetLessonsWithCourseDetailsAsync(Guid courseId);
        Task<int> GetNextOrderByCourseAsync(Guid courseId);
    }
}
