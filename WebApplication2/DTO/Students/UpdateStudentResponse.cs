using IE3_P1.Data;

namespace IE3_P1.DTO.Students
{
    public class UpdateStudentResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public Gender Gender { get; set; }
        public int CourseId { get; set; }
    }
}