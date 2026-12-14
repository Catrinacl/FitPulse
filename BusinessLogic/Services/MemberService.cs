using DataAccess.Repositories;
using DTO;

namespace BusinessLogic.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<List<MemberDTO>> GetAllAsync()
        {
            return await _memberRepository.GetAllAsync();
        }

        public async Task<MemberDTO?> GetByIdAsync(int id)
        {
            return await _memberRepository.GetByIdAsync(id);
        }

        public async Task<MemberDTO?> GetByMemberNumberAsync(string memberNumber)
        {
            return await _memberRepository.GetByMemberNumberAsync(memberNumber);
        }

        public async Task<MemberDTO> CreateAsync(MemberDTO dto)
        {
            ValidateMemberFields(dto);

            var existingNumber = await _memberRepository.GetByMemberNumberAsync(dto.MemberNumber);
            if (existingNumber != null)
                throw new Exception("Nummer allerede i brug");

            return await _memberRepository.AddAsync(dto);
        }

        public async Task UpdateAsync(MemberDTO dto)
        {
            ValidateMemberFields(dto);

            var existing = await _memberRepository.GetByIdAsync(dto.Id);
            if (existing == null)
                throw new Exception("Medlemmet blev ikke fundet!");

            var existingNumber = await _memberRepository.GetByMemberNumberAsync(dto.MemberNumber);
            if (existingNumber != null && existingNumber.Id != dto.Id)
                throw new Exception("Nummer allerede i brug");

            await _memberRepository.UpdateAsync(dto);
        }

        private static void ValidateMemberFields(MemberDTO dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new Exception("Navn skal udfyldes!");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new Exception("E-mail skal udfyldes!");

            if (string.IsNullOrWhiteSpace(dto.MemberNumber))
                throw new Exception("Nummer skal udfyldes!");
        }
    }
}