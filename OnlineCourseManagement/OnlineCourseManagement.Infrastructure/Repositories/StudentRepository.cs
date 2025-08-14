using Microsoft.EntityFrameworkCore;
using OnlineCourseManagement.Domain.Entities;
using OnlineCourseManagement.Domain.Repositories;
using OnlineCourseManagement.Infrastructure.Data;

namespace OnlineCourseManagement.Infrastructure.Repositories
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        public StudentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Student?> GetStudentWithEnrollmentsAsync(Guid id)
        {
            return await _dbSet
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                .ThenInclude(c => c.Instructor)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Course>> GetEnrolledCoursesAsync(Guid studentId)
        {
            return await _context.Enrollments
                .Where(e => e.StudentId == studentId)
                .Include(e => e.Course)
                .ThenInclude(c => c.Instructor)
                .Include(e => e.Course.Lessons)
                .Select(e => e.Course)
                .ToListAsync();
        }

        public async Task<Student?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .FirstOrDefaultAsync(s => s.Email == email);
        }
    }
}
