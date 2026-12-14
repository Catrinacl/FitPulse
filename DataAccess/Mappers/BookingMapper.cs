using DataAccess.Model;
using DTO;

namespace DataAccess.Mappers
{
    public static class BookingMapper
    {
        public static BookingDTO ToDTO(Booking entity)
        {
            return new BookingDTO
            {
                Id = entity.Id,
                MemberId = entity.MemberId,
                MemberName = entity.Member?.Name ?? string.Empty,
                MemberNumber = entity.Member?.MemberNumber ?? string.Empty,
                FitnessClassId = entity.FitnessClassId,
                ClassTypeName = entity.FitnessClass?.ClassType?.Name ?? string.Empty,
                Room = entity.FitnessClass?.Room ?? string.Empty,
                ClassStartTime = entity.FitnessClass?.StartTime ?? DateTime.MinValue,
                ClassEndTime = entity.FitnessClass?.EndTime ?? DateTime.MinValue,
                InstructorName = entity.FitnessClass?.Instructor?.Name ?? string.Empty,
                BookingTime = entity.BookingTime,
                IsCheckedIn = entity.IsCheckedIn
            };
        }

        public static Booking ToEntity(CreateBookingDTO dto)
        {
            return new Booking
            {
                MemberId = dto.MemberId,
                FitnessClassId = dto.FitnessClassId,
                BookingTime = DateTime.Now,
                IsCheckedIn = false
            };
        }
    }
}