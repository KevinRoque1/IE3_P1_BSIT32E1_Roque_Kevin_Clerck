using System.ComponentModel.DataAnnotations;

namespace IE3_P1.DTO.Enrolments
{
    public class UpdateEnrollmentRequest
    {
        public int Id { get; set; }

        public int? StudentId { get; set; }

        public int? CourseId { get; set; }

        public DateTime? EnrollDate { get; set; }
    }
}