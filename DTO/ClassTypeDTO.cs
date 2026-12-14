using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class ClassTypeDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Skriv et holdnavn!")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(60, 120, ErrorMessage = "Varighed skal være mellem 60 og 120 minutter")]
        public int DefaultDurationMinutes { get; set; }

        [Required(ErrorMessage = "Vælg en sværhedsgrad!")]
        [MaxLength(50)]
        public string DifficultyLevel { get; set; } = "Middel";
    }
}
