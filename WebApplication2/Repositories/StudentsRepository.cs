using Microsoft.EntityFrameworkCore;
using IE3_P1.Data;
using IE3_P1.DTO.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IE3_P1.Repositories
{
    public class StudentsRepository : IStudentsRepository
    {
        private readonly SqliteDbContext _context;

        public StudentsRepository(SqliteDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StudentResponse>> GetAllAsync()
        {
            return await _context.Students
                .Select(s => new StudentResponse
                {
                    Id = s.Id,
                    Name = s.Name,
                    Email = s.Email,
                    Gender = s.Gender,
                    CourseId = s.CourseId
                })
                .ToListAsync();
        }

        public async Task<StudentResponse?> GetByIdAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return null;

            return new StudentResponse
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Gender = student.Gender,
                CourseId = student.CourseId
            };
        }

        public async Task<CreateStudentResponse> CreateAsync(CreateStudentRequest dto)
        {
            var entity = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Gender = dto.Gender,
                CourseId = dto.CourseId
            };

            await _context.Students.AddAsync(entity);
            await _context.SaveChangesAsync();

            return new CreateStudentResponse
            {
                Id = entity.Id,
                Name = entity.Name,
                Email = entity.Email,
                Gender = entity.Gender,
                CourseId = entity.CourseId
            };
        }

        public async Task UpdateAsync(int id, UpdateStudentRequest dto)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) throw new KeyNotFoundException($"Student with Id {id} not found.");

            if (dto.Name != null) student.Name = dto.Name;
            if (dto.Email != null) student.Email = dto.Email;
            if (dto.Gender.HasValue) student.Gender = dto.Gender.Value;
            if (dto.CourseId.HasValue) student.CourseId = dto.CourseId.Value;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) throw new KeyNotFoundException($"Student with Id {id} not found.");

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }
}