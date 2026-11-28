using System.Collections.Generic;
using System.Threading.Tasks;
using IE3_P1.DTO.Subjects;

namespace IE3_P1.Repositories
{
    public interface ISubjectsRepository
    {
        Task<IEnumerable<SubjectResponse>> GetAllAsync();
        Task<SubjectResponse?> GetByIdAsync(int id);
        Task<CreateSubjectResponse> CreateAsync(CreateSubjectRequest dto);
        Task UpdateAsync(int id, UpdateSubjectRequest dto);
        Task DeleteAsync(int id);
    }
}