using System.ComponentModel.DataAnnotations;
using IE3_P1.Data;

namespace IE3_P1.DTO.Students
{
    public class UpdateStudentRequest
    {
        public int Id { get; set; }

        [StringLength(200)]
        public string? Name { get; set; }

        [EmailAddress]
        [StringLength(200)]
        public string? Email { get; set; }

        public Gender? Gender { get; set; }

        public int? CourseId { get; set; }
    }
}