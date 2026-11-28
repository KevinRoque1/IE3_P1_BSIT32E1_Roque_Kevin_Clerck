using System.ComponentModel.DataAnnotations;

namespace IE3_P1.Data
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(10, MinimumLength = 3)]
        public string Code { get; set; } = default!;

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = default!;

        [Required]
        [StringLength(100)]
        public string Subject { get; set; } = default!;

        [Required]
        [Range(0.5, 6.0)]
        public decimal Credits { get; set; }
    }
}