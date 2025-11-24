using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace StudentManagementApi.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FirstName { get; set; } = null!;

        [Required, MaxLength(100)]
        public string LastName { get; set; } = null!;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required, EmailAddress, MaxLength(200)]
        public string Email { get; set; } = null!;

        // Navigation property
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
