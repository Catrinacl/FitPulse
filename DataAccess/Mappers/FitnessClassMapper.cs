using DataAccess.Model;
using DTO;

namespace DataAccess.Mappers
{
    public static class FitnessClassMapper
    {
        public static FitnessClassDTO ToDTO(FitnessClass entity)
        {
            return new FitnessClassDTO
            {
                Id = entity.Id,
                ClassTypeId = entity.ClassTypeId,
                ClassTypeName = entity.ClassType?.Name ?? string.Empty,
                Description = entity.ClassType?.Description ?? string.Empty,
                DifficultyLevel = entity.ClassType?.DifficultyLevel ?? string.Empty,
                InstructorId = entity.InstructorId,
                InstructorName = entity.Instructor?.Name ?? string.Empty,
                Room = entity.Room,
                StartTime = entity.StartTime,
                EndTime = entity.EndTime,
                MaxCapacity = entity.MaxCapacity,
                BookedCount = entity.Bookings?.Count ?? 0
            };
        }

        public static FitnessClass ToEntity(FitnessClassDTO dto)
        {
            return new FitnessClass
            {
                Id = dto.Id,
                ClassTypeId = dto.ClassTypeId,
                InstructorId = dto.InstructorId,
                Room = dto.Room,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                MaxCapacity = dto.MaxCapacity
            };
        }
    }
}