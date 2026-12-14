using DataAccess.Model;
using DTO;

namespace DataAccess.Mappers
{
    public static class MemberMapper
    {
        public static MemberDTO ToDTO(Member entity)
        {
            return new MemberDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                Email = entity.Email,
                PhoneNumber = entity.PhoneNumber,
                MemberNumber = entity.MemberNumber,
                MembershipType = entity.MembershipType.ToString()
            };
        }

        public static Member ToEntity(MemberDTO dto)
        {
            Enum.TryParse<MembershipStatus>(dto.MembershipType, true, out var status);

            return new Member
            {
                Id = dto.Id,
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                MemberNumber = dto.MemberNumber,
                MembershipType = status
            };
        }
    }
}