using BusinessLogic.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace FitPulseAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet("by-number/{memberNumber}")]
        public async Task<ActionResult<MemberDTO>> GetByMemberNumber(string memberNumber)
        {
            var member = await _memberService.GetByMemberNumberAsync(memberNumber);

            if (member == null)
            {
                return NotFound("Intet medlem med det nummer!");
            }
            else
            {
                return Ok(member);
            }
        }
    }
}