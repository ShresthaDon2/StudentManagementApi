using System;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.DTOs
{
    public class StudentCreateDto
    {
        [Required, MaxLength(100)]
        public string FirstName { get; set; } = null!;

        [Required, MaxLength(100)]
        public string LastName { get; set; } = null!;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required, EmailAddress, MaxLength(200)]
        public string Email { get; set; } = null!;
    }

    public class StudentUpdateDto : StudentCreateDto { }

    public class StudentReadDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; } = null!;
    }
}
