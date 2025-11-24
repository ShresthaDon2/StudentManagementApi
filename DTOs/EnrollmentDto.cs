using System;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementApi.DTOs
{
    public class EnrollmentCreateDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }

        public DateTime? EnrollmentDate { get; set; }
    }

    public class EnrollmentReadDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; }
    }
}
