using System.Collections.Generic;
using System.Threading.Tasks;
using IE3_P1.DTO.Enrolments;

namespace IE3_P1.Repositories
{
    public interface IEnrollmentsRepository
    {
        Task<IEnumerable<GetEnrollmentDetailDTO>> GetAllAsync();
        Task<GetEnrollmentDetailDTO?> GetByIdAsync(int id);
        Task<CreateEnrollmentResponse> CreateAsync(CreateEnrollmentRequest dto);
        Task UpdateAsync(int id, UpdateEnrollmentRequest dto);
        Task DeleteAsync(int id);
    }
}