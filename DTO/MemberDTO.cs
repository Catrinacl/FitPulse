using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class MemberDTO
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

        [Required]
        public string MembershipType { get; set; } = "Aktiv";
    }
}
