using System.ComponentModel.DataAnnotations;

namespace IE3_P1.DTO.Subjects
{
    public class CreateSubjectRequest
    {
        [Required]
        [StringLength(10, MinimumLength = 3)]
        public string Code { get; set; } = default!;

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = default!;

        [StringLength(500)]
        public string? Description { get; set; }
    }
}