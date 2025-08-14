using Microsoft.EntityFrameworkCore;
using OnlineCourseManagement.Domain.Entities;
using OnlineCourseManagement.Domain.Repositories;
using OnlineCourseManagement.Infrastructure.Data;

namespace OnlineCourseManagement.Infrastructure.Repositories
{
    public class LessonRepository : GenericRepository<Lesson>, ILessonRepository
    {
        public LessonRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Lesson>> GetLessonsByCourseAsync(Guid courseId)
        {
            return await _dbSet
                .Where(l => l.CourseId == courseId)
                .OrderBy(l => l.Order)
                .ToListAsync();
        }

        public async Task<Lesson?> GetLessonWithCourseAsync(Guid id)
        {
            return await _dbSet
                .Include(l => l.Course)
                .ThenInclude(c => c.Instructor)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<IEnumerable<Lesson>> SearchLessonsByTitleAsync(string title, int page = 1, int pageSize = 10)
        {
            return await _dbSet
                .Where(l => l.Title.Contains(title))
                .Include(l => l.Course)
                .ThenInclude(c => c.Instructor)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<Lesson>> GetLessonsWithCourseDetailsAsync(Guid courseId)
        {
            return await _dbSet
                .Where(l => l.CourseId == courseId)
                .Include(l => l.Course)
                .ThenInclude(c => c.Instructor)
                .OrderBy(l => l.Order)
                .ToListAsync();
        }

        public async Task<int> GetNextOrderByCourseAsync(Guid courseId)
        {
            var maxOrder = await _dbSet
                .Where(l => l.CourseId == courseId)
                .MaxAsync(l => (int?)l.Order) ?? 0;
            return maxOrder + 1;
        }
    }
}
