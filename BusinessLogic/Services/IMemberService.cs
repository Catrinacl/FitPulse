using DTO;

namespace BusinessLogic.Services
{
    public interface IMemberService
    {
        Task<List<MemberDTO>> GetAllAsync();
        Task<MemberDTO?> GetByIdAsync(int id);
        Task<MemberDTO?> GetByMemberNumberAsync(string memberNumber);
        Task<MemberDTO> CreateAsync(MemberDTO dto);
        Task UpdateAsync(MemberDTO dto);
    }
}