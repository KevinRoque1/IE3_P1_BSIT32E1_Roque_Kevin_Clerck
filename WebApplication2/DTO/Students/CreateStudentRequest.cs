using System.ComponentModel.DataAnnotations;
using IE3_P1.Data;

namespace IE3_P1.DTO.Students
{
    public class CreateStudentRequest
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = default!;

        [Required]
        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; } = default!;

        [Required]
        public Gender Gender { get; set; }

        public int CourseId { get; set; }
    }
}