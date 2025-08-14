using Microsoft.EntityFrameworkCore;
using OnlineCourseManagement.Domain.Entities;
using OnlineCourseManagement.Domain.Repositories;
using OnlineCourseManagement.Infrastructure.Data;

namespace OnlineCourseManagement.Infrastructure.Repositories
{
    public class InstructorRepository : GenericRepository<Instructor>, IInstructorRepository
    {
        public InstructorRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Instructor?> GetInstructorWithCoursesAsync(Guid id)
        {
            return await _dbSet
                .Include(i => i.Courses)
                .ThenInclude(c => c.Lessons)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<IEnumerable<Instructor>> GetInstructorsWithCoursesAsync()
        {
            return await _dbSet
                .Include(i => i.Courses)
                .ToListAsync();
        }

        public async Task<Instructor?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .FirstOrDefaultAsync(i => i.Email == email);
        }
    }
}
