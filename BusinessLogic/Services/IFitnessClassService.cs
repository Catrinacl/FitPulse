using DTO;

namespace BusinessLogic.Services
{
    public interface IFitnessClassService
    {
        Task<List<FitnessClassDTO>> GetAllAsync();
        Task<List<FitnessClassDTO>> GetUpcomingAsync(DateTime? date = null, int? classTypeId = null, int? instructorId = null);
        Task<List<FitnessClassDTO>> GetByInstructorIdAsync(int instructorId);
        Task<FitnessClassDTO?> GetByIdAsync(int id);
        Task<FitnessClassDTO> CreateAsync(FitnessClassDTO dto);
        Task UpdateAsync(FitnessClassDTO dto);
        Task DeleteAsync(int id);
    }
}