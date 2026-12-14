using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class CreateBookingDTO
    {
        [Required]
        public int MemberId { get; set; }

        [Required]
        public int FitnessClassId { get; set; }
    }
}