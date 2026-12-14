using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace DataAccess.Model
{
    public class Instructor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Navn mangler!")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-mail mangler!")]
        [EmailAddress(ErrorMessage = "Ugyldig e-mailadresse")]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Angiv mindst én kompetence")]
        [MaxLength(250)]
        public string Specialties { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<FitnessClass> FitnessClasses { get; set; } = new List<FitnessClass>();
    }
}
