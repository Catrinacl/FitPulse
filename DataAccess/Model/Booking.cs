using System.ComponentModel.DataAnnotations;

namespace DataAccess.Model
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public int MemberId { get; set; }
        public Member? Member { get; set; }

        [Required]
        public int FitnessClassId { get; set; }
        public FitnessClass? FitnessClass { get; set; }

        public DateTime BookingTime { get; set; } = DateTime.Now;

        public bool IsCheckedIn { get; set; } = false;
    }
}
