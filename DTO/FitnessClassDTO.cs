using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class FitnessClassDTO
    {
        public int Id { get; set; }

        [Required]
        public int ClassTypeId { get; set; }
        public string ClassTypeName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string DifficultyLevel { get; set; } = string.Empty;

        [Required]
        public int InstructorId { get; set; }
        public string InstructorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lokale/sal skal angives")]
        [MaxLength(50)]
        public string Room { get; set; } = string.Empty;

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [Range(1, 100, ErrorMessage = "Kapacitet skal være mellem 1 og 100")]
        public int MaxCapacity { get; set; }

        public int BookedCount { get; set; }
        public int AvailableSpots => MaxCapacity - BookedCount;
    }
}
