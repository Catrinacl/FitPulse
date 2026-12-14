using DataAccess.Context;
using DataAccess.Mappers;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class FitnessClassRepository : IFitnessClassRepository
    {
        private readonly FitPulseDbContext _context;

        public FitnessClassRepository(FitPulseDbContext context)
        {
            _context = context;
        }

        public async Task<List<FitnessClassDTO>> GetAllAsync()
        {
            var classes = await _context.FitnessClasses
                .Include(fc => fc.ClassType)
                .Include(fc => fc.Instructor)
                .Include(fc => fc.Bookings)
                .OrderBy(fc => fc.StartTime)
                .ToListAsync();

            return classes.Select(FitnessClassMapper.ToDTO).ToList();
        }

        public async Task<List<FitnessClassDTO>> GetUpcomingAsync(DateTime? date = null, int? classTypeId = null, int? instructorId = null)
        {
            var query = _context.FitnessClasses
                .Include(fc => fc.ClassType)
                .Include(fc => fc.Instructor)
                .Include(fc => fc.Bookings)
                .Where(fc => fc.StartTime >= DateTime.Now);

            if (date.HasValue)
            {
                query = query.Where(fc => fc.StartTime.Date == date.Value.Date);
            }

            if (classTypeId.HasValue)
            {
                query = query.Where(fc => fc.ClassTypeId == classTypeId.Value);
            }

            if (instructorId.HasValue)
            {
                query = query.Where(fc => fc.InstructorId == instructorId.Value);
            }

            var classes = await query
                .OrderBy(fc => fc.StartTime)
                .ToListAsync();

            return classes.Select(FitnessClassMapper.ToDTO).ToList();
        }

        public async Task<List<FitnessClassDTO>> GetByInstructorIdAsync(int instructorId)
        {
            var classes = await _context.FitnessClasses
                .Include(fc => fc.ClassType)
                .Include(fc => fc.Instructor)
                .Include(fc => fc.Bookings)
                .Where(fc => fc.InstructorId == instructorId)
                .OrderBy(fc => fc.StartTime)
                .ToListAsync();

            return classes.Select(FitnessClassMapper.ToDTO).ToList();
        }

        public async Task<FitnessClassDTO?> GetByIdAsync(int id)
        {
            var fitnessClass = await _context.FitnessClasses
                .Include(fc => fc.ClassType)
                .Include(fc => fc.Instructor)
                .Include(fc => fc.Bookings)
                .FirstOrDefaultAsync(fc => fc.Id == id);

            return fitnessClass == null ? null : FitnessClassMapper.ToDTO(fitnessClass);
        }

        public async Task<FitnessClassDTO> AddAsync(FitnessClassDTO dto)
        {
            var entity = FitnessClassMapper.ToEntity(dto);
            _context.FitnessClasses.Add(entity);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(entity.Id))!;
        }

        public async Task UpdateAsync(FitnessClassDTO dto)
        {
            var existing = await _context.FitnessClasses.FindAsync(dto.Id);
            if (existing == null) return;

            existing.ClassTypeId = dto.ClassTypeId;
            existing.InstructorId = dto.InstructorId;
            existing.Room = dto.Room;
            existing.StartTime = dto.StartTime;
            existing.EndTime = dto.EndTime;
            existing.MaxCapacity = dto.MaxCapacity;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _context.FitnessClasses.FindAsync(id);
            if (existing == null) return;

            _context.FitnessClasses.Remove(existing);
            await _context.SaveChangesAsync();
        }
    }
}