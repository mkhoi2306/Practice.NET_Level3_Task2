using OnlineCourseManagement.Domain.Common;
using OnlineCourseManagement.Domain.Entities;

namespace OnlineCourseManagement.Domain.Repositories
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        Task<Student?> GetStudentWithEnrollmentsAsync(Guid id);
        Task<IEnumerable<Course>> GetEnrolledCoursesAsync(Guid studentId);
        Task<Student?> GetByEmailAsync(string email);
    }
}
