using OnlineCourseManagement.Domain.Common;
using OnlineCourseManagement.Domain.Entities;

namespace OnlineCourseManagement.Domain.Repositories
{
    public interface IInstructorRepository : IGenericRepository<Instructor>
    {
        Task<Instructor?> GetInstructorWithCoursesAsync(Guid id);
        Task<IEnumerable<Instructor>> GetInstructorsWithCoursesAsync();
        Task<Instructor?> GetByEmailAsync(string email);
    }
}
