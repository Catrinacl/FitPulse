using DataAccess.Context;
using DataAccess.Mappers;
using DataAccess.Model;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly FitPulseDbContext _context;

        public MemberRepository(FitPulseDbContext context)
        {
            _context = context;
        }

        public async Task<List<MemberDTO>> GetAllAsync()
        {
            var members = await _context.Members
                .OrderBy(m => m.Name)
                .ToListAsync();

            return members.Select(MemberMapper.ToDTO).ToList();
        }

        public async Task<MemberDTO?> GetByIdAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);
            return member == null ? null : MemberMapper.ToDTO(member);
        }

        public async Task<MemberDTO?> GetByMemberNumberAsync(string memberNumber)
        {
            var member = await _context.Members
                .FirstOrDefaultAsync(m => m.MemberNumber == memberNumber);

            return member == null ? null : MemberMapper.ToDTO(member);
        }

        public async Task<MemberDTO> AddAsync(MemberDTO dto)
        {
            var entity = MemberMapper.ToEntity(dto);
            _context.Members.Add(entity);
            await _context.SaveChangesAsync();

            return MemberMapper.ToDTO(entity);
        }

        public async Task UpdateAsync(MemberDTO dto)
        {
            var existing = await _context.Members.FindAsync(dto.Id);
            if (existing == null) return;

            Enum.TryParse<MembershipStatus>(dto.MembershipType, true, out var status);

            existing.Name = dto.Name;
            existing.Email = dto.Email;
            existing.PhoneNumber = dto.PhoneNumber;
            existing.MemberNumber = dto.MemberNumber;
            existing.MembershipType = status;

            await _context.SaveChangesAsync();
        }
    }
}