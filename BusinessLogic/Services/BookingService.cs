using DataAccess.Repositories;
using DTO;

namespace BusinessLogic.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IFitnessClassRepository _fitnessClassRepository;
        private readonly IMemberRepository _memberRepository;

        public BookingService(
            IBookingRepository bookingRepository,
            IFitnessClassRepository fitnessClassRepository,
            IMemberRepository memberRepository)
        {
            _bookingRepository = bookingRepository;
            _fitnessClassRepository = fitnessClassRepository;
            _memberRepository = memberRepository;
        }

        public async Task<List<BookingDTO>> GetByMemberIdAsync(int memberId)
        {
            return await _bookingRepository.GetByMemberIdAsync(memberId);
        }

        public async Task<List<BookingDTO>> GetByFitnessClassIdAsync(int fitnessClassId)
        {
            return await _bookingRepository.GetByFitnessClassIdAsync(fitnessClassId);
        }

        public async Task<BookingDTO?> GetByIdAsync(int id)
        {
            return await _bookingRepository.GetByIdAsync(id);
        }

        public async Task<BookingDTO> BookClassAsync(CreateBookingDTO dto)
        {
            var member = await _memberRepository.GetByIdAsync(dto.MemberId);
            if (member == null)
                throw new Exception("Medlemm ikke fundet!");

            bool isActiveMember =
                string.Equals(member.MembershipType, "Aktiv", StringComparison.OrdinalIgnoreCase);

            if (!isActiveMember)
                throw new Exception("Medlemsskab skal være aktiv for at booke!");

            var fitnessClass = await _fitnessClassRepository.GetByIdAsync(dto.FitnessClassId);
            if (fitnessClass == null)
                throw new Exception("Hold ikke fundet!");

            if (fitnessClass.StartTime <= DateTime.Now)
                throw new Exception("Holdet er allerede startet - kan ikke bookes");

            if (fitnessClass.BookedCount >= fitnessClass.MaxCapacity)
                throw new Exception("Holdet er fuldt booket");

            bool alreadyBooked = await _bookingRepository.IsMemberBookedAsync(dto.MemberId, dto.FitnessClassId);
            if (alreadyBooked)
                throw new Exception("Du er allerede tilmeldt holdet!");

            return await _bookingRepository.AddAsync(dto);
        }

        public async Task CancelBookingAsync(int bookingId)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null)
                throw new Exception("Bookingen blev ikke fundet!");

            if (booking.ClassStartTime <= DateTime.Now)
                throw new Exception("Du kan ikke afmelde bookingen - holdet er allerede startet");

            await _bookingRepository.DeleteAsync(bookingId);
        }

        public async Task CheckInMemberAsync(int bookingId, bool isCheckedIn)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            if (booking == null)
                throw new Exception("Booking ikke fundet!");

            await _bookingRepository.SetCheckInStatusAsync(bookingId, isCheckedIn);
        }
    }
}