using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.DTOs
{
    public class CourseCreateDto
    {
        [Required, MaxLength(200)]
        public string Name { get; set; } = null!;

        [MaxLength(1000)]
        public string? Description { get; set; }
    }

    public class CourseUpdateDto : CourseCreateDto { }

    public class CourseReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }
}
