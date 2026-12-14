using DTO;

namespace DataAccess.Repositories
{
    public interface IMemberRepository
    {
        Task<List<MemberDTO>> GetAllAsync();
        Task<MemberDTO?> GetByIdAsync(int id);
        Task<MemberDTO?> GetByMemberNumberAsync(string memberNumber);
        Task<MemberDTO> AddAsync(MemberDTO dto);
        Task UpdateAsync(MemberDTO dto);
    }
}