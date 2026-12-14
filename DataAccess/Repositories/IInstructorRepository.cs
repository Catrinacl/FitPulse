using DTO;

namespace DataAccess.Repositories
{
    public interface IInstructorRepository
    {
        Task<List<InstructorDTO>> GetAllAsync();
        Task<List<InstructorDTO>> GetActiveAsync();
        Task<InstructorDTO?> GetByIdAsync(int id);
        Task<InstructorDTO> AddAsync(InstructorDTO dto);
        Task UpdateAsync(InstructorDTO dto);
        Task DeactivateAsync(int id);
    }
}