using Microsoft.AspNetCore.Mvc;
using StudentManagementApi.Repositories;
using StudentManagementApi.DTOs;
using StudentManagementApi.Models;

namespace StudentManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _repo;

        public StudentsController(IStudentRepository repo) => _repo = repo;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentReadDto>>> GetAll()
        {
            var students = await _repo.GetAllAsync();
            var dto = students.Select(s => new StudentReadDto {
                Id = s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                DateOfBirth = s.DateOfBirth,
                Email = s.Email
            });
            return Ok(dto);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudentReadDto>> GetById(int id)
        {
            var student = await _repo.GetByIdAsync(id);
            if (student is null) return NotFound();
            var dto = new StudentReadDto {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                DateOfBirth = student.DateOfBirth,
                Email = student.Email
            };
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<StudentReadDto>> Create([FromBody] StudentCreateDto createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var student = new Student {
                FirstName = createDto.FirstName,
                LastName = createDto.LastName,
                DateOfBirth = createDto.DateOfBirth,
                Email = createDto.Email
            };

            var created = await _repo.AddAsync(student);

            var readDto = new StudentReadDto {
                Id = created.Id,
                FirstName = created.FirstName,
                LastName = created.LastName,
                DateOfBirth = created.DateOfBirth,
                Email = created.Email
            };

            return CreatedAtAction(nameof(GetById), new { id = readDto.Id }, readDto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentUpdateDto updateDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var existing = await _repo.GetByIdAsync(id);
            if (existing is null) return NotFound();

            existing.FirstName = updateDto.FirstName;
            existing.LastName = updateDto.LastName;
            existing.DateOfBirth = updateDto.DateOfBirth;
            existing.Email = updateDto.Email;

            await _repo.UpdateAsync(existing);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing is null) return NotFound();

            await _repo.DeleteAsync(existing);
            return NoContent();
        }
    }
}
