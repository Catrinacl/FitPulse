using DTO;

namespace DataAccess.Repositories
{
    public interface IFitnessClassRepository
    {
        Task<List<FitnessClassDTO>> GetAllAsync();
        Task<List<FitnessClassDTO>> GetUpcomingAsync(DateTime? date = null, int? classTypeId = null, int? instructorId = null);
        Task<List<FitnessClassDTO>> GetByInstructorIdAsync(int instructorId);
        Task<FitnessClassDTO?> GetByIdAsync(int id);
        Task<FitnessClassDTO> AddAsync(FitnessClassDTO dto);
        Task UpdateAsync(FitnessClassDTO dto);
        Task DeleteAsync(int id);
    }
}