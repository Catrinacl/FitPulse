using BusinessLogic.Services;
using DataAccess.Repositories;
using DTO;

namespace Tests
{
    public class BookingServiceTests
    {
        [Fact]
        public async Task BookClassAsync_ValidBooking_ReturnsBooking()
        {
            // Arrange
            var memberRepo = new FakeMemberRepository(new MemberDTO
            {
                Id = 1,
                Name = "Anders And",
                MemberNumber = "M1001",
                MembershipType = "Aktiv"
            });

            var classRepo = new FakeFitnessClassRepository(new FitnessClassDTO
            {
                Id = 10,
                ClassTypeName = "Spinning",
                StartTime = DateTime.Now.AddDays(1),
                MaxCapacity = 20,
                BookedCount = 5
            });

            var bookingRepo = new FakeBookingRepository(alreadyBooked: false);
            var service = new BookingService(bookingRepo, classRepo, memberRepo);

            var dto = new CreateBookingDTO { MemberId = 1, FitnessClassId = 10 };

            // Act
            var result = await service.BookClassAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.MemberId);
            Assert.Equal(10, result.FitnessClassId);
        }

        [Fact]
        public async Task BookClassAsync_ClassIsFull_ThrowsException()
        {
            // Arrange
            var memberRepo = new FakeMemberRepository(new MemberDTO
            {
                Id = 1,
                MembershipType = "Aktiv"
            });

            var classRepo = new FakeFitnessClassRepository(new FitnessClassDTO
            {
                Id = 10,
                StartTime = DateTime.Now.AddDays(1),
                MaxCapacity = 10,
                BookedCount = 10
            });

            var bookingRepo = new FakeBookingRepository(alreadyBooked: false);
            var service = new BookingService(bookingRepo, classRepo, memberRepo);

            var dto = new CreateBookingDTO { MemberId = 1, FitnessClassId = 10 };

            // Act og Assert
            var ex = await Assert.ThrowsAsync<Exception>(() => service.BookClassAsync(dto));
            Assert.Equal("Holdet er fuldt booket", ex.Message);
        }

        [Fact]
        public async Task BookClassAsync_AlreadyBooked_ThrowsException()
        {
            // Arrange
            var memberRepo = new FakeMemberRepository(new MemberDTO
            {
                Id = 1,
                MembershipType = "Aktiv"
            });

            var classRepo = new FakeFitnessClassRepository(new FitnessClassDTO
            {
                Id = 10,
                StartTime = DateTime.Now.AddDays(1),
                MaxCapacity = 20,
                BookedCount = 5
            });

            var bookingRepo = new FakeBookingRepository(alreadyBooked: true);
            var service = new BookingService(bookingRepo, classRepo, memberRepo);

            var dto = new CreateBookingDTO { MemberId = 1, FitnessClassId = 10 };

            // Act og Assert
            var ex = await Assert.ThrowsAsync<Exception>(() => service.BookClassAsync(dto));
            Assert.Equal("Du er allerede tilmeldt holdet!", ex.Message);
        }

        [Fact]
        public async Task BookClassAsync_MemberOnBero_ThrowsException()
        {
            // Arrange
            var memberRepo = new FakeMemberRepository(new MemberDTO
            {
                Id = 1,
                MembershipType = "Bero"
            });

            var classRepo = new FakeFitnessClassRepository(new FitnessClassDTO
            {
                Id = 10,
                StartTime = DateTime.Now.AddDays(1),
                MaxCapacity = 20,
                BookedCount = 5
            });

            var bookingRepo = new FakeBookingRepository(alreadyBooked: false);
            var service = new BookingService(bookingRepo, classRepo, memberRepo);

            var dto = new CreateBookingDTO { MemberId = 1, FitnessClassId = 10 };

            // Act og Assert
            var ex = await Assert.ThrowsAsync<Exception>(() => service.BookClassAsync(dto));
            Assert.Equal("Medlemsskab skal være aktiv for at booke!", ex.Message);
        }
    }

    public class FakeMemberRepository : IMemberRepository
    {
        private readonly MemberDTO? _member;
        public FakeMemberRepository(MemberDTO? member) => _member = member;

        public Task<List<MemberDTO>> GetAllAsync() => Task.FromResult(new List<MemberDTO>());
        public Task<MemberDTO?> GetByIdAsync(int id) => Task.FromResult(_member);
        public Task<MemberDTO?> GetByMemberNumberAsync(string memberNumber) => Task.FromResult(_member);
        public Task<MemberDTO> AddAsync(MemberDTO dto) => Task.FromResult(dto);
        public Task UpdateAsync(MemberDTO dto) => Task.CompletedTask;
    }

    public class FakeFitnessClassRepository : IFitnessClassRepository
    {
        private readonly FitnessClassDTO? _fitnessClass;
        public FakeFitnessClassRepository(FitnessClassDTO? fitnessClass) => _fitnessClass = fitnessClass;

        public Task<List<FitnessClassDTO>> GetAllAsync() => Task.FromResult(new List<FitnessClassDTO>());
        public Task<List<FitnessClassDTO>> GetUpcomingAsync(DateTime? date = null, int? classTypeId = null, int? instructorId = null) => Task.FromResult(new List<FitnessClassDTO>());
        public Task<List<FitnessClassDTO>> GetByInstructorIdAsync(int instructorId) => Task.FromResult(new List<FitnessClassDTO>());
        public Task<FitnessClassDTO?> GetByIdAsync(int id) => Task.FromResult(_fitnessClass);
        public Task<FitnessClassDTO> AddAsync(FitnessClassDTO dto) => Task.FromResult(dto);
        public Task UpdateAsync(FitnessClassDTO dto) => Task.CompletedTask;
        public Task DeleteAsync(int id) => Task.CompletedTask;
    }

    public class FakeBookingRepository : IBookingRepository
    {
        private readonly bool _alreadyBooked;
        public FakeBookingRepository(bool alreadyBooked) => _alreadyBooked = alreadyBooked;

        public Task<List<BookingDTO>> GetByMemberIdAsync(int memberId) => Task.FromResult(new List<BookingDTO>());
        public Task<List<BookingDTO>> GetByFitnessClassIdAsync(int fitnessClassId) => Task.FromResult(new List<BookingDTO>());
        public Task<BookingDTO?> GetByIdAsync(int id) => Task.FromResult<BookingDTO?>(null);
        public Task<bool> IsMemberBookedAsync(int memberId, int fitnessClassId) => Task.FromResult(_alreadyBooked);
        public Task<BookingDTO> AddAsync(CreateBookingDTO dto) => Task.FromResult(new BookingDTO
        {
            Id = 1,
            MemberId = dto.MemberId,
            FitnessClassId = dto.FitnessClassId,
            BookingTime = DateTime.Now
        });
        public Task DeleteAsync(int bookingId) => Task.CompletedTask;
        public Task SetCheckInStatusAsync(int bookingId, bool isCheckedIn) => Task.CompletedTask;
    }
}