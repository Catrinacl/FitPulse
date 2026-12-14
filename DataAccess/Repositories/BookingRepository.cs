using DataAccess.Context;
using DataAccess.Mappers;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly FitPulseDbContext _context;

        public BookingRepository(FitPulseDbContext context)
        {
            _context = context;
        }

        public async Task<List<BookingDTO>> GetByMemberIdAsync(int memberId)
        {
            var bookings = await _context.Bookings
                .Include(b => b.Member)
                .Include(b => b.FitnessClass)
                    .ThenInclude(fc => fc!.ClassType)
                .Include(b => b.FitnessClass)
                    .ThenInclude(fc => fc!.Instructor)
                .Where(b => b.MemberId == memberId)
                .OrderBy(b => b.FitnessClass!.StartTime)
                .ToListAsync();

            return bookings.Select(BookingMapper.ToDTO).ToList();
        }

        public async Task<List<BookingDTO>> GetByFitnessClassIdAsync(int fitnessClassId)
        {
            var bookings = await _context.Bookings
                .Include(b => b.Member)
                .Include(b => b.FitnessClass)
                    .ThenInclude(fc => fc!.ClassType)
                .Include(b => b.FitnessClass)
                    .ThenInclude(fc => fc!.Instructor)
                .Where(b => b.FitnessClassId == fitnessClassId)
                .OrderBy(b => b.Member!.Name)
                .ToListAsync();

            return bookings.Select(BookingMapper.ToDTO).ToList();
        }

        public async Task<BookingDTO?> GetByIdAsync(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Member)
                .Include(b => b.FitnessClass)
                    .ThenInclude(fc => fc!.ClassType)
                .Include(b => b.FitnessClass)
                    .ThenInclude(fc => fc!.Instructor)
                .FirstOrDefaultAsync(b => b.Id == id);

            return booking == null ? null : BookingMapper.ToDTO(booking);
        }

        public async Task<bool> IsMemberBookedAsync(int memberId, int fitnessClassId)
        {
            return await _context.Bookings
                .AnyAsync(b => b.MemberId == memberId && b.FitnessClassId == fitnessClassId);
        }

        public async Task<BookingDTO> AddAsync(CreateBookingDTO dto)
        {
            var entity = BookingMapper.ToEntity(dto);
            _context.Bookings.Add(entity);
            await _context.SaveChangesAsync();

            return (await GetByIdAsync(entity.Id))!;
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _context.Bookings.FindAsync(id);
            if (existing == null) return;

            _context.Bookings.Remove(existing);
            await _context.SaveChangesAsync();
        }

        public async Task SetCheckInStatusAsync(int bookingId, bool isCheckedIn)
        {
            var existing = await _context.Bookings.FindAsync(bookingId);
            if (existing == null) return;

            existing.IsCheckedIn = isCheckedIn;
            await _context.SaveChangesAsync();
        }
    }
}