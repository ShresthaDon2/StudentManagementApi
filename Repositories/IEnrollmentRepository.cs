using System.Collections.Generic;
using System.Threading.Tasks;
using StudentManagementApi.Models;

namespace StudentManagementApi.Repositories
{
    public interface IEnrollmentRepository
    {
        Task<Enrollment> AddAsync(Enrollment enrollment);
        Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId);
        Task<bool> ExistsAsync(int id);
    }
}
