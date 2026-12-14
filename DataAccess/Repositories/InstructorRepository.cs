using DataAccess.Context;
using DataAccess.Mappers;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class InstructorRepository : IInstructorRepository
    {
        private readonly FitPulseDbContext _context;

        public InstructorRepository(FitPulseDbContext context)
        {
            _context = context;
        }

        public async Task<List<InstructorDTO>> GetAllAsync()
        {
            var instructors = await _context.Instructors
                .OrderBy(i => i.Name)
                .ToListAsync();

            return instructors.Select(InstructorMapper.ToDTO).ToList();
        }

        public async Task<List<InstructorDTO>> GetActiveAsync()
        {
            var instructors = await _context.Instructors
                .Where(i => i.IsActive)
                .OrderBy(i => i.Name)
                .ToListAsync();

            return instructors.Select(InstructorMapper.ToDTO).ToList();
        }

        public async Task<InstructorDTO?> GetByIdAsync(int id)
        {
            var instructor = await _context.Instructors.FindAsync(id);
            return instructor == null ? null : InstructorMapper.ToDTO(instructor);
        }

        public async Task<InstructorDTO> AddAsync(InstructorDTO dto)
        {
            var entity = InstructorMapper.ToEntity(dto);
            _context.Instructors.Add(entity);
            await _context.SaveChangesAsync();

            return InstructorMapper.ToDTO(entity);
        }

        public async Task UpdateAsync(InstructorDTO dto)
        {
            var existing = await _context.Instructors.FindAsync(dto.Id);
            if (existing == null) return;

            existing.Name = dto.Name;
            existing.Email = dto.Email;
            existing.Specialties = dto.Specialties;
            existing.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
        }

        public async Task DeactivateAsync(int id)
        {
            var existing = await _context.Instructors.FindAsync(id);
            if (existing == null) return;

            existing.IsActive = false;
            await _context.SaveChangesAsync();
        }
    }
}