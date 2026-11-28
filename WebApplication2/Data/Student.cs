using System.ComponentModel.DataAnnotations;

namespace IE3_P1.Data
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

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

        public Course? Course { get; set; }
    }

    public enum Gender
    {
        Male,
        Female,
        DoNotSpecify
    }
}