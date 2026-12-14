using DataAccess.Repositories;
using DTO;

namespace BusinessLogic.Services
{
    public class FitnessClassService : IFitnessClassService
    {
        private readonly IFitnessClassRepository _fitnessClassRepository;
        private readonly IInstructorRepository _instructorRepository;
        private readonly IClassTypeRepository _classTypeRepository;

        public FitnessClassService(
            IFitnessClassRepository fitnessClassRepository,
            IInstructorRepository instructorRepository,
            IClassTypeRepository classTypeRepository)
        {
            _fitnessClassRepository = fitnessClassRepository;
            _instructorRepository = instructorRepository;
            _classTypeRepository = classTypeRepository;
        }

        public async Task<List<FitnessClassDTO>> GetAllAsync()
        {
            return await _fitnessClassRepository.GetAllAsync();
        }

        public async Task<List<FitnessClassDTO>> GetUpcomingAsync(DateTime? date = null, int? classTypeId = null, int? instructorId = null)
        {
            return await _fitnessClassRepository.GetUpcomingAsync(date, classTypeId, instructorId);
        }

        public async Task<List<FitnessClassDTO>> GetByInstructorIdAsync(int instructorId)
        {
            return await _fitnessClassRepository.GetByInstructorIdAsync(instructorId);
        }

        public async Task<FitnessClassDTO?> GetByIdAsync(int id)
        {
            return await _fitnessClassRepository.GetByIdAsync(id);
        }

        public async Task<FitnessClassDTO> CreateAsync(FitnessClassDTO dto)
        {
            ValidateBasicFields(dto);

            if (dto.StartTime <= DateTime.Now)
                throw new Exception("Tidspunktet skal ligge i fremtiden!");

            await ValidateRelationsAndScheduleAsync(dto, ignoreClassId: null);

            return await _fitnessClassRepository.AddAsync(dto);
        }

        public async Task UpdateAsync(FitnessClassDTO dto)
        {
            ValidateBasicFields(dto);

            var existing = await _fitnessClassRepository.GetByIdAsync(dto.Id);
            if (existing == null)
                throw new Exception("Hold ikke fundet!");

            if (dto.MaxCapacity < existing.BookedCount)
                throw new Exception($"Kapaciteten kan ikke sættes under antal allerede tilmeldte ({existing.BookedCount}).");

            await ValidateRelationsAndScheduleAsync(dto, ignoreClassId: dto.Id);

            await _fitnessClassRepository.UpdateAsync(dto);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _fitnessClassRepository.GetByIdAsync(id);
            if (existing == null)
                throw new Exception("Hold ikke fundet!");

            if (existing.BookedCount > 0)
                throw new Exception("Kan ikke slette, når der er tilmeldte!");

            await _fitnessClassRepository.DeleteAsync(id);
        }

        private static void ValidateBasicFields(FitnessClassDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Room))
                throw new Exception("SKAL udfyldes!");

            if (dto.MaxCapacity <= 0)
                throw new Exception("Max kapacitet skal være større end 0");

            if (dto.EndTime <= dto.StartTime)
                throw new Exception("Sluttidspunktet skal være efter starttidspunktet");
        }

        private async Task ValidateRelationsAndScheduleAsync(FitnessClassDTO dto, int? ignoreClassId)
        {
            var classType = await _classTypeRepository.GetByIdAsync(dto.ClassTypeId);
            if (classType == null)
                throw new Exception("Holdtype findes ikke!");

            var instructor = await _instructorRepository.GetByIdAsync(dto.InstructorId);
            if (instructor == null)
                throw new Exception("Instruktør findes ikke!");

            if (!instructor.IsActive)
                throw new Exception("Instruktøren er ikke aktiv - valg en anden");

            var instructorClasses = await _fitnessClassRepository.GetByInstructorIdAsync(dto.InstructorId);
            bool hasOverlap = instructorClasses.Any(fc =>
                fc.Id != ignoreClassId &&
                dto.StartTime < fc.EndTime &&
                dto.EndTime > fc.StartTime);

            if (hasOverlap)
                throw new Exception("Instruktøren har et andet hold i tidsrummet");
        }
    }
}