using DTO;

namespace DataAccess.Repositories
{
    public interface IClassTypeRepository
    {
        Task<List<ClassTypeDTO>> GetAllAsync();
        Task<ClassTypeDTO?> GetByIdAsync(int id);
        Task<ClassTypeDTO> AddAsync(ClassTypeDTO dto);
        Task UpdateAsync(ClassTypeDTO dto);
        Task DeleteAsync(int id);
    }
}