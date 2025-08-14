using OnlineCourseManagement.Domain.Common;
using OnlineCourseManagement.Domain.Entities;

namespace OnlineCourseManagement.Domain.Repositories
{
    public interface IEnrollmentRepository : IGenericRepository<Enrollment>
    {
        Task<Enrollment?> GetEnrollmentAsync(Guid studentId, Guid courseId);
        Task<IEnumerable<Enrollment>> GetEnrollmentsByStudentAsync(Guid studentId);
        Task<IEnumerable<Enrollment>> GetEnrollmentsByCourseAsync(Guid courseId);
        Task<bool> IsStudentEnrolledAsync(Guid studentId, Guid courseId);
    }
}
