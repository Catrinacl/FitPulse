using DataAccess.Repositories;
using DTO;

namespace BusinessLogic.Services
{
    public class InstructorService : IInstructorService
    {
        private readonly IInstructorRepository _instructorRepository;

        public InstructorService(IInstructorRepository instructorRepository)
        {
            _instructorRepository = instructorRepository;
        }

        public async Task<List<InstructorDTO>> GetAllAsync()
        {
            return await _instructorRepository.GetAllAsync();
        }

        public async Task<List<InstructorDTO>> GetActiveAsync()
        {
            return await _instructorRepository.GetActiveAsync();
        }

        public async Task<InstructorDTO?> GetByIdAsync(int id)
        {
            return await _instructorRepository.GetByIdAsync(id);
        }

        public async Task<InstructorDTO> CreateAsync(InstructorDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Navn skal udfyldes!");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new Exception("E-mail skal udfyldes!");

            dto.IsActive = true;
            return await _instructorRepository.AddAsync(dto);
        }

        public async Task UpdateAsync(InstructorDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Navn skal udfyldes!");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new Exception("E-mail skal udfyldes!");

            var existing = await _instructorRepository.GetByIdAsync(dto.Id);
            if (existing == null)
                throw new Exception("Ingen instruktør fundet");

            await _instructorRepository.UpdateAsync(dto);
        }

        public async Task DeactivateAsync(int id)
        {
            var existing = await _instructorRepository.GetByIdAsync(id);
            if (existing == null)
                throw new Exception("Ingen instruktør fundet");

            await _instructorRepository.DeactivateAsync(id);
        }
    }
}