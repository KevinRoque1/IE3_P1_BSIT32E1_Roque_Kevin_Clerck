using Microsoft.EntityFrameworkCore;
using IE3_P1.Data;
using IE3_P1.DTO.Enrolments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IE3_P1.Repositories
{
    public class EnrollmentsRepository : IEnrollmentsRepository
    {
        private readonly SqliteDbContext _context;

        public EnrollmentsRepository(SqliteDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GetEnrollmentDetailDTO>> GetAllAsync()
        {
            return await _context.Enrollments
                .Select(e => new GetEnrollmentDetailDTO
                {
                    Id = e.Id,
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    EnrollDate = e.EnrollDate
                })
                .ToListAsync();
        }

        public async Task<GetEnrollmentDetailDTO?> GetByIdAsync(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) return null;

            return new GetEnrollmentDetailDTO
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrollDate = enrollment.EnrollDate
            };
        }

        public async Task<CreateEnrollmentResponse> CreateAsync(CreateEnrollmentRequest dto)
        {
            // Course must exist
            var course = await _context.Courses.FindAsync(dto.CourseId);
            if (course == null)
                throw new KeyNotFoundException($"Course with Id {dto.CourseId} not found.");

            // Student can ONLY be created here
            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Gender = dto.Gender,
                CourseId = dto.CourseId
            };

            var enrollment = new Enrollment
            {
                Student = student,               // linked by navigation, EF sets StudentId on save
                CourseId = dto.CourseId,
                EnrollDate = dto.EnrollDate
            };

            // Link existing subjects only (unknown ids are ignored)
            if (dto.SubjectIds != null && dto.SubjectIds.Count > 0)
            {
                enrollment.Subjects = await _context.Subjects
                    .Where(s => dto.SubjectIds.Contains(s.Id))
                    .ToListAsync();
            }

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();   // ONE save = Student + Enrollment together, or nothing

            return new CreateEnrollmentResponse
            {
                Id = enrollment.Id,
                StudentId = student.Id,
                CourseId = enrollment.CourseId,
                EnrollDate = enrollment.EnrollDate,
                Subjects = enrollment.Subjects
                    .Select(s => new CreateEnrollmentResponse.SubjectSummary { Id = s.Id, Name = s.Name })
                    .ToList(),
                Student = new CreateEnrollmentResponse.StudentDetails
                {
                    Id = student.Id,
                    Name = student.Name,
                    Email = student.Email,
                    Gender = student.Gender,
                    CourseId = student.CourseId
                },
                Course = new CreateEnrollmentResponse.CourseSummary
                {
                    Id = course.Id,
                    Name = course.Title
                }
            };
        }

        public async Task UpdateAsync(int id, UpdateEnrollmentRequest dto)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) throw new KeyNotFoundException($"Enrollment with Id {id} not found.");

            if (dto.StudentId.HasValue) enrollment.StudentId = dto.StudentId.Value;   // re-point to an EXISTING student; never creates one
            if (dto.CourseId.HasValue) enrollment.CourseId = dto.CourseId.Value;
            if (dto.EnrollDate.HasValue) enrollment.EnrollDate = dto.EnrollDate.Value;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            // Load the enrolment WITH its subjects so EF can unlink them first
            var enrollment = await _context.Enrollments
                .Include(e => e.Subjects)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enrollment == null)
                throw new KeyNotFoundException($"Enrollment with Id {id} not found.");

            // Detach the subjects (the subjects themselves are NOT deleted)
            enrollment.Subjects.Clear();

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
        }
    }
}