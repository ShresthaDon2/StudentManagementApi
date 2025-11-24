using Microsoft.AspNetCore.Mvc;
using StudentManagementApi.Repositories;
using StudentManagementApi.DTOs;
using StudentManagementApi.Models;

namespace StudentManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseRepository _repo;

        public CoursesController(ICourseRepository repo) => _repo = repo;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CourseReadDto>>> GetAll()
        {
            var courses = await _repo.GetAllAsync();
            var dto = courses.Select(c => new CourseReadDto {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            });
            return Ok(dto);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CourseReadDto>> GetById(int id)
        {
            var course = await _repo.GetByIdAsync(id);
            if (course is null) return NotFound();

            var dto = new CourseReadDto {
                Id = course.Id,
                Name = course.Name,
                Description = course.Description
            };
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<CourseReadDto>> Create([FromBody] CourseCreateDto createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var course = new Course {
                Name = createDto.Name,
                Description = createDto.Description
            };

            var created = await _repo.AddAsync(course);
            var readDto = new CourseReadDto {
                Id = created.Id,
                Name = created.Name,
                Description = created.Description
            };
            return CreatedAtAction(nameof(GetById), new { id = readDto.Id }, readDto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CourseUpdateDto updateDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _repo.GetByIdAsync(id);
            if (existing is null) return NotFound();

            existing.Name = updateDto.Name;
            existing.Description = updateDto.Description;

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
