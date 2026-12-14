using BusinessLogic.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace FitPulseAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FitnessClassesController : ControllerBase
    {
        private readonly IFitnessClassService _fitnessClassService;

        public FitnessClassesController(IFitnessClassService fitnessClassService)
        {
            _fitnessClassService = fitnessClassService;
        }

        [HttpGet("upcoming")]
        public async Task<ActionResult<List<FitnessClassDTO>>> GetUpcoming(
            [FromQuery] DateTime? date = null,
            [FromQuery] int? classTypeId = null,
            [FromQuery] int? instructorId = null)
        {
            var classes = await _fitnessClassService.GetUpcomingAsync(date, classTypeId, instructorId);
            return Ok(classes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FitnessClassDTO>> GetById(int id)
        {
            var fitnessClass = await _fitnessClassService.GetByIdAsync(id);

            if (fitnessClass == null)
            {
                return NotFound("Hold ikke fundet!");
            }
            else
            {
                return Ok(fitnessClass);
            }
        }
    }
}