using Microsoft.EntityFrameworkCore;
using IE3_P1.Data;
using IE3_P1.DTO.Subjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IE3_P1.Repositories
{
    public class SubjectsRepository : ISubjectsRepository
    {
        private readonly SqliteDbContext _context;

        public SubjectsRepository(SqliteDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SubjectResponse>> GetAllAsync()
        {
            return await _context.Subjects
                .Select(s => new SubjectResponse
                {
                    Id = s.Id,
                    Code = s.Code,
                    Name = s.Name,
                    Description = s.Description
                })
                .ToListAsync();
        }

        public async Task<SubjectResponse?> GetByIdAsync(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null) return null;

            return new SubjectResponse
            {
                Id = subject.Id,
                Code = subject.Code,
                Name = subject.Name,
                Description = subject.Description
            };
        }

        public async Task<CreateSubjectResponse> CreateAsync(CreateSubjectRequest dto)
        {
            var entity = new Subject
            {
                Code = dto.Code!,
                Name = dto.Name!,
                Description = dto.Description
            };

            await _context.Subjects.AddAsync(entity);
            await _context.SaveChangesAsync();

            return new CreateSubjectResponse
            {
                Id = entity.Id,
                Code = entity.Code,
                Name = entity.Name,
                Description = entity.Description
            };
        }

        public async Task UpdateAsync(int id, UpdateSubjectRequest dto)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null) throw new KeyNotFoundException($"Subject with Id {id} not found.");

            if (dto.Code != null) subject.Code = dto.Code;
            if (dto.Name != null) subject.Name = dto.Name;
            if (dto.Description != null) subject.Description = dto.Description;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null) throw new KeyNotFoundException($"Subject with Id {id} not found.");

            _context.Subjects.Remove(subject);
            await _context.SaveChangesAsync();
        }
    }
}