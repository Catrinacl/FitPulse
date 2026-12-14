

namespace DTO
{
    public class BookingDTO
    {
        public int Id { get; set; }

        public int MemberId { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string MemberNumber { get; set; } = string.Empty;

        public int FitnessClassId { get; set; }
        public string ClassTypeName { get; set; } = string.Empty;
        public string Room { get; set; } = string.Empty;
        public DateTime ClassStartTime { get; set; }
        public DateTime ClassEndTime { get; set; }
        public string InstructorName { get; set; } = string.Empty;

        public DateTime BookingTime { get; set; }
        public bool IsCheckedIn { get; set; }
    }
}
