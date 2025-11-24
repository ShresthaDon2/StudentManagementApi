using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Data;
using StudentManagementApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudentManagementApi.Repositories
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly AppDbContext _db;
        public EnrollmentRepository(AppDbContext db) => _db = db;

        public async Task<Enrollment> AddAsync(Enrollment enrollment)
        {
            _db.Enrollments.Add(enrollment);
            await _db.SaveChangesAsync();
            return enrollment;
        }

        public async Task<IEnumerable<Enrollment>> GetByStudentIdAsync(int studentId)
        {
            return await _db.Enrollments
                .Include(e => e.Course)
                .Where(e => e.StudentId == studentId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _db.Enrollments.AnyAsync(e => e.Id == id);
        }
    }
}
