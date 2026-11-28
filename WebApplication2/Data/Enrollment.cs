using System.ComponentModel.DataAnnotations;

namespace IE3_P1.Data
{
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        public DateTime EnrollDate { get; set; }

        public Student? Student { get; set; }
        public Course? Course { get; set; }
        public List<Subject> Subjects { get; set; } = new List<Subject>();
    }
}