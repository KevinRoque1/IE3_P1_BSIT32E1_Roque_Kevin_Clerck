namespace IE3_P1.DTO.Enrolments
{
    public class UpdateEnrollmentResponse
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollDate { get; set; }
    }
}