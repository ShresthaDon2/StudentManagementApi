using Microsoft.AspNetCore.Mvc;
using StudentManagementApi.Repositories;
using StudentManagementApi.DTOs;
using StudentManagementApi.Models;

namespace StudentManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentRepository _enrollmentRepo;
        private readonly IStudentRepository _studentRepo;
        private readonly ICourseRepository _courseRepo;

        public EnrollmentsController(
            IEnrollmentRepository enrollmentRepo,
            IStudentRepository studentRepo,
            ICourseRepository courseRepo)
        {
            _enrollmentRepo = enrollmentRepo;
            _studentRepo = studentRepo;
            _courseRepo = courseRepo;
        }

        [HttpPost]
        public async Task<ActionResult<EnrollmentReadDto>> Enroll([FromBody] EnrollmentCreateDto createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Validate student & course exist
            if (!await _studentRepo.ExistsAsync(createDto.StudentId))
                return BadRequest(new { message = "Student not found." });

            if (!await _courseRepo.ExistsAsync(createDto.CourseId))
                return BadRequest(new { message = "Course not found." });

            var enrollment = new Enrollment
            {
                StudentId = createDto.StudentId,
                CourseId = createDto.CourseId,
                EnrollmentDate = createDto.EnrollmentDate ?? DateTime.UtcNow
            };

            var created = await _enrollmentRepo.AddAsync(enrollment);

            var dto = new EnrollmentReadDto
            {
                Id = created.Id,
                StudentId = created.StudentId,
                CourseId = created.CourseId,
                EnrollmentDate = created.EnrollmentDate
            };

            return CreatedAtAction(nameof(GetByStudent), new { studentId = dto.StudentId }, dto);
        }

        [HttpGet("student/{studentId:int}")]
        public async Task<ActionResult<IEnumerable<object>>> GetByStudent(int studentId)
        {
            if (!await _studentRepo.ExistsAsync(studentId)) return NotFound();

            var enrollments = await _enrollmentRepo.GetByStudentIdAsync(studentId);

            // Return course info and enrollment date to satisfy "Get all courses a student is enrolled in"
            var result = enrollments.Select(e => new {
                e.CourseId,
                CourseName = e.Course?.Name,
                e.EnrollmentDate
            });

            return Ok(result);
        }
    }
}
