using Microsoft.EntityFrameworkCore;
using OnlineCourseManagement.Domain.Entities;
using OnlineCourseManagement.Domain.Enums;
using OnlineCourseManagement.Domain.Repositories;
using OnlineCourseManagement.Infrastructure.Data;

namespace OnlineCourseManagement.Infrastructure.Repositories
{
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        public CourseRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Course?> GetCourseWithLessonsAsync(Guid id)
        {
            return await _dbSet
                .Include(c => c.Lessons.OrderBy(l => l.Order))
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Course?> GetCourseWithInstructorAsync(Guid id)
        {
            return await _dbSet
                .Include(c => c.Instructor)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Course?> GetCourseWithAllDetailsAsync(Guid id)
        {
            return await _dbSet
                .Include(c => c.Instructor)
                .Include(c => c.Lessons.OrderBy(l => l.Order))
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Course>> GetCoursesByInstructorAsync(Guid instructorId)
        {
            return await _dbSet
                .Where(c => c.InstructorId == instructorId)
                .Include(c => c.Lessons)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Course>> GetAvailableCoursesAsync()
        {
            return await _dbSet
                .Where(c => c.Status == CourseStatus.Active)
                .Include(c => c.Instructor)
                .Include(c => c.Lessons)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Course>> SearchCoursesByTitleAsync(string title, int page = 1, int pageSize = 10)
        {
            return await _dbSet
                .Where(c => c.Title.Contains(title))
                .Include(c => c.Instructor)
                .Include(c => c.Lessons)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<Course>> GetCoursesByStatusAsync(CourseStatus status)
        {
            return await _dbSet
                .Where(c => c.Status == status)
                .Include(c => c.Instructor)
                .Include(c => c.Lessons)
                .ToListAsync();
        }

        public async Task<bool> CanDeleteCourseAsync(Guid courseId)
        {
            var course = await GetByIdAsync(courseId);
            return course?.CanBeDeleted() ?? false;
        }

        public async Task<bool> CanModifyCourseAsync(Guid courseId, Guid instructorId)
        {
            var course = await GetByIdAsync(courseId);
            return course?.CanBeModifiedBy(instructorId) ?? false;
        }
    }
}
