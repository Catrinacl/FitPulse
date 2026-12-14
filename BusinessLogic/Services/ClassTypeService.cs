using DataAccess.Repositories;
using DTO;

namespace BusinessLogic.Services
{
    public class ClassTypeService : IClassTypeService
    {
        private readonly IClassTypeRepository _classTypeRepository;

        public ClassTypeService(IClassTypeRepository classTypeRepository)
        {
            _classTypeRepository = classTypeRepository;
        }

        public async Task<List<ClassTypeDTO>> GetAllAsync()
        {
            return await _classTypeRepository.GetAllAsync();
        }

        public async Task<ClassTypeDTO?> GetByIdAsync(int id)
        {
            return await _classTypeRepository.GetByIdAsync(id);
        }

        public async Task<ClassTypeDTO> CreateAsync(ClassTypeDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Navn skal udfyldes!");

            if (dto.DefaultDurationMinutes <= 0)
                throw new Exception("Varigheden skal være mere end 0 min!");

            return await _classTypeRepository.AddAsync(dto);
        }

        public async Task UpdateAsync(ClassTypeDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Navn skal udfyldes!");

            if (dto.DefaultDurationMinutes <= 0)
                throw new Exception("Varigheden skal være mere end 0 min!");

            var existing = await _classTypeRepository.GetByIdAsync(dto.Id);
            if (existing == null)
                throw new Exception("Typen blev ikke fundet!");

            await _classTypeRepository.UpdateAsync(dto);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _classTypeRepository.GetByIdAsync(id);
            if (existing == null)
                throw new Exception("Typen blev ikke fundet!");

            await _classTypeRepository.DeleteAsync(id);
        }
    }
}