using DataAccess.Model;
using DTO;

namespace DataAccess.Mappers
{
    public static class InstructorMapper
    {
        public static InstructorDTO ToDTO(Instructor entity)
        {
            return new InstructorDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                Email = entity.Email,
                Specialties = entity.Specialties,
                IsActive = entity.IsActive
            };
        }

        public static Instructor ToEntity(InstructorDTO dto)
        {
            return new Instructor
            {
                Id = dto.Id,
                Name = dto.Name,
                Email = dto.Email,
                Specialties = dto.Specialties,
                IsActive = dto.IsActive
            };
        }
    }
}