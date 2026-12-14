using DTO;

namespace BusinessLogic.Services
{
    public interface IBookingService
    {
        Task<List<BookingDTO>> GetByMemberIdAsync(int memberId);
        Task<List<BookingDTO>> GetByFitnessClassIdAsync(int fitnessClassId);
        Task<BookingDTO?> GetByIdAsync(int id);
        Task<BookingDTO> BookClassAsync(CreateBookingDTO dto);
        Task CancelBookingAsync(int bookingId);
        Task CheckInMemberAsync(int bookingId, bool isCheckedIn);
    }
}