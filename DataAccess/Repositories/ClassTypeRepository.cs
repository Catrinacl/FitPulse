using DataAccess.Context;
using DataAccess.Mappers;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class ClassTypeRepository : IClassTypeRepository
    {
        private readonly FitPulseDbContext _context;

        public ClassTypeRepository(FitPulseDbContext context)
        {
            _context = context;
        }

        public async Task<List<ClassTypeDTO>> GetAllAsync()
        {
            var classTypes = await _context.ClassTypes
                .OrderBy(ct => ct.Name)
                .ToListAsync();

            return classTypes.Select(ClassTypeMapper.ToDTO).ToList();
        }

        public async Task<ClassTypeDTO?> GetByIdAsync(int id)
        {
            var classType = await _context.ClassTypes.FindAsync(id);
            return classType == null ? null : ClassTypeMapper.ToDTO(classType);
        }

        public async Task<ClassTypeDTO> AddAsync(ClassTypeDTO dto)
        {
            var entity = ClassTypeMapper.ToEntity(dto);
            _context.ClassTypes.Add(entity);
            await _context.SaveChangesAsync();

            return ClassTypeMapper.ToDTO(entity);
        }

        public async Task UpdateAsync(ClassTypeDTO dto)
        {
            var existing = await _context.ClassTypes.FindAsync(dto.Id);
            if (existing == null) return;

            existing.Name = dto.Name;
            existing.Description = dto.Description;
            existing.DefaultDurationMinutes = dto.DefaultDurationMinutes;
            existing.DifficultyLevel = dto.DifficultyLevel;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _context.ClassTypes.FindAsync(id);
            if (existing == null) return;

            _context.ClassTypes.Remove(existing);
            await _context.SaveChangesAsync();
        }
    }
}