using System.ComponentModel.DataAnnotations;

namespace IE3_P1.DTO.Subjects
{
    public class UpdateSubjectRequest
    {
        public int Id { get; set; }

        [StringLength(10, MinimumLength = 3)]
        public string? Code { get; set; }

        [StringLength(200)]
        public string? Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }
    }
}