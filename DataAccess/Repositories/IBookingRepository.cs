using DTO;

namespace DataAccess.Repositories
{
    public interface IBookingRepository
    {
        Task<List<BookingDTO>> GetByMemberIdAsync(int memberId);
        Task<List<BookingDTO>> GetByFitnessClassIdAsync(int fitnessClassId);
        Task<BookingDTO?> GetByIdAsync(int id);
        Task<bool> IsMemberBookedAsync(int memberId, int fitnessClassId);
        Task<BookingDTO> AddAsync(CreateBookingDTO dto);
        Task DeleteAsync(int id);
        Task SetCheckInStatusAsync(int bookingId, bool isCheckedIn);
    }
}