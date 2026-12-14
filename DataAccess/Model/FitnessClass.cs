using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace DataAccess.Model
{
    public class FitnessClass
    {
        public int Id { get; set; }

        [Required]
        public int ClassTypeId { get; set; }
        public ClassType? ClassType { get; set; }

        [Required]
        public int InstructorId { get; set; }
        public Instructor? Instructor { get; set; }

        [Required(ErrorMessage = "Lokale/sal skal angives")]
        [MaxLength(50)]
        public string Room { get; set; } = string.Empty;

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        [Range(1, 100, ErrorMessage = "Kapacitet skal være mellem 1 og 100")]
        public int MaxCapacity { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
