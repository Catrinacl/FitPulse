using DTO;
using System.Net.Http.Json;

namespace MemberMAUI.Services
{
    public class FitPulseApiService
    {
        private readonly HttpClient _httpClient;

        public MemberDTO? CurrentMember { get; set; }

        public FitPulseApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7201/")
            };
        }

        public async Task<MemberDTO?> LoginAsync(string memberNumber)
        {
            var response = await _httpClient.GetAsync($"api/members/by-number/{memberNumber}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(string.IsNullOrWhiteSpace(error) ? "Medlem ikke fundet" : error);
            }

            CurrentMember = await response.Content.ReadFromJsonAsync<MemberDTO>();
            return CurrentMember;
        }

        public async Task<List<ClassTypeDTO>> GetClassTypesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ClassTypeDTO>>("api/classtypes") ?? new List<ClassTypeDTO>();
        }

        public async Task<List<InstructorDTO>> GetInstructorsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<InstructorDTO>>("api/instructors") ?? new List<InstructorDTO>();
        }

        public async Task<List<FitnessClassDTO>> GetUpcomingClassesAsync(DateTime? date = null, int? classTypeId = null, int? instructorId = null)
        {
            var queryParams = new List<string>();

            if (date.HasValue)
                queryParams.Add($"date={date.Value:yyyy-MM-dd}");
            if (classTypeId.HasValue && classTypeId.Value > 0)
                queryParams.Add($"classTypeId={classTypeId.Value}");
            if (instructorId.HasValue && instructorId.Value > 0)
                queryParams.Add($"instructorId={instructorId.Value}");

            string url = "api/fitnessclasses/upcoming";
            if (queryParams.Any())
                url += "?" + string.Join("&", queryParams);

            return await _httpClient.GetFromJsonAsync<List<FitnessClassDTO>>(url) ?? new List<FitnessClassDTO>();
        }

        public async Task<List<BookingDTO>> GetMyBookingsAsync()
        {
            if (CurrentMember == null)
                return new List<BookingDTO>();

            return await _httpClient.GetFromJsonAsync<List<BookingDTO>>($"api/bookings/member/{CurrentMember.Id}") ?? new List<BookingDTO>();
        }

        public async Task BookClassAsync(int fitnessClassId)
        {
            if (CurrentMember == null)
                throw new Exception("Du skal være logget ind for at booke!");

            var dto = new CreateBookingDTO
            {
                MemberId = CurrentMember.Id,
                FitnessClassId = fitnessClassId
            };

            var response = await _httpClient.PostAsJsonAsync("api/bookings", dto);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(string.IsNullOrWhiteSpace(error) ? "Kunne ikke booke holdet" : error);
            }
        }

        public async Task CancelBookingAsync(int bookingId)
        {
            var response = await _httpClient.DeleteAsync($"api/bookings/{bookingId}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(string.IsNullOrWhiteSpace(error) ? "Kunne ikke afmelde" : error);
            }
        }
    }
}