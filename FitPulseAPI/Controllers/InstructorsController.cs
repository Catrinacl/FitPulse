using BusinessLogic.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace FitPulseAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InstructorsController : ControllerBase
    {
        private readonly IInstructorService _instructorService;

        public InstructorsController(IInstructorService instructorService)
        {
            _instructorService = instructorService;
        }

        [HttpGet]
        public async Task<ActionResult<List<InstructorDTO>>> GetActive()
        {
            var instructors = await _instructorService.GetActiveAsync();
            return Ok(instructors);
        }
    }
}