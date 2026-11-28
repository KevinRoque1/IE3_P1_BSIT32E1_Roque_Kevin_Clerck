using System.Collections.Generic;
using System.Threading.Tasks;
using IE3_P1.DTO.Students;

namespace IE3_P1.Repositories
{
    public interface IStudentsRepository
    {
        Task<IEnumerable<StudentResponse>> GetAllAsync();
        Task<StudentResponse?> GetByIdAsync(int id);
        Task<CreateStudentResponse> CreateAsync(CreateStudentRequest dto);
        Task UpdateAsync(int id, UpdateStudentRequest dto);
        Task DeleteAsync(int id);
    }
}