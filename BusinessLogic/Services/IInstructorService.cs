using DTO;

namespace BusinessLogic.Services
{
    public interface IInstructorService
    {
        Task<List<InstructorDTO>> GetAllAsync();
        Task<List<InstructorDTO>> GetActiveAsync();
        Task<InstructorDTO?> GetByIdAsync(int id);
        Task<InstructorDTO> CreateAsync(InstructorDTO dto);
        Task UpdateAsync(InstructorDTO dto);
        Task DeactivateAsync(int id);
    }
}