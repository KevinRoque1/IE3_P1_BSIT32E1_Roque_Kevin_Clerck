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
            // ⚠️ POST create: a student is NOT yet existing. The request carries student details
            //    (name, email, gender, ...) + courseId + subjectIds — NOT a studentId.
            // ⚠️ Student can ONLY be created here (in enrolment). No other code path may add a Student.
            //    Create ONE student for THIS single enrolled student, in the SAME unit of work.
            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Gender = dto.Gender,
                CourseId = dto.CourseId
            };
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();          // assigns student.Id

            var enrollment = new Enrollment
            {
                StudentId = student.Id,                 // link enrolment to the just-created student
                CourseId = dto.CourseId,
                EnrollDate = dto.EnrollDate
            };

            // Never create a Student from StudentsController or any other endpoint.

            // An enrolment can add subjects to a single enrolled student on create:
            //   attach existing Subjects (by id) to THIS enrolment's single student. Subjects are
            //   created via the Subjects feature; here we only link them. Unknown ids are ignored.
            if (dto.SubjectIds != null && dto.SubjectIds.Count > 0)
            {
                enrollment.Subjects = await _context.Subjects
                    .Where(s => dto.SubjectIds.Contains(s.Id))
                    .ToListAsync();
            }

            await _context.Enrollments.AddAsync(enrollment);
            await _context.SaveChangesAsync();

            // Create-enrolment response: enrolment + ALL subjects + single student + course.
            var course = await _context.Courses.FindAsync(enrollment.CourseId);   // Course.Id (+ name field)

            return new CreateEnrollmentResponse
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrollDate = enrollment.EnrollDate,

                // all subjects added to this single enrolled student — each Id + Name
                Subjects = enrollment.Subjects
                    .Select(s => new CreateEnrollmentResponse.SubjectSummary { Id = s.Id, Name = s.Name })
                    .ToList(),

                // the single enrolled student — Id + all details
                Student = new CreateEnrollmentResponse.StudentDetails
                {
                    Id = student.Id,
                    Name = student.Name,
                    Email = student.Email,
                    Gender = student.Gender,
                    CourseId = student.CourseId
                },

                // the course — Id + Name (Course.Title / Course.Name)
                Course = new CreateEnrollmentResponse.CourseSummary
                {
                    Id = enrollment.CourseId,
                    Name = course?.Title ?? string.Empty   // Course name; use Course.Name if that field exists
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
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) throw new KeyNotFoundException($"Enrollment with Id {id} not found.");

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
        }
    }
}