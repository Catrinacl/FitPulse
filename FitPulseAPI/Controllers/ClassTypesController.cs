using BusinessLogic.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace FitPulseAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassTypesController : ControllerBase
    {
        private readonly IClassTypeService _classTypeService;

        public ClassTypesController(IClassTypeService classTypeService)
        {
            _classTypeService = classTypeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ClassTypeDTO>>> GetAll()
        {
            var classTypes = await _classTypeService.GetAllAsync();
            return Ok(classTypes);
        }
    }
}