using DTO;

namespace BusinessLogic.Services
{
    public interface IClassTypeService
    {
        Task<List<ClassTypeDTO>> GetAllAsync();
        Task<ClassTypeDTO?> GetByIdAsync(int id);
        Task<ClassTypeDTO> CreateAsync(ClassTypeDTO dto);
        Task UpdateAsync(ClassTypeDTO dto);
        Task DeleteAsync(int id);
    }
}