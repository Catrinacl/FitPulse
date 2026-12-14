using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace DataAccess.Model
{
    public enum MembershipStatus
    {
        Aktiv, Bero
    }

    public class Member
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string MemberNumber { get; set; } = string.Empty;

        public MembershipStatus MembershipType { get; set; } = MembershipStatus.Aktiv;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
