using DataAccess.Model;
using DTO;

namespace DataAccess.Mappers
{
    public static class ClassTypeMapper
    {
        public static ClassTypeDTO ToDTO(ClassType entity)
        {
            return new ClassTypeDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                DefaultDurationMinutes = entity.DefaultDurationMinutes,
                DifficultyLevel = entity.DifficultyLevel
            };
        }

        public static ClassType ToEntity(ClassTypeDTO dto)
        {
            return new ClassType
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                DefaultDurationMinutes = dto.DefaultDurationMinutes,
                DifficultyLevel = dto.DifficultyLevel
            };
        }
    }
}