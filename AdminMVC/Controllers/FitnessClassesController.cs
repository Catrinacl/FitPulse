using BusinessLogic.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdminMVC.Controllers
{
    public class FitnessClassesController : Controller
    {
        private readonly IFitnessClassService _fitnessClassService;
        private readonly IClassTypeService _classTypeService;
        private readonly IInstructorService _instructorService;
        private readonly IBookingService _bookingService;

        public FitnessClassesController(
            IFitnessClassService fitnessClassService,
            IClassTypeService classTypeService,
            IInstructorService instructorService,
            IBookingService bookingService)
        {
            _fitnessClassService = fitnessClassService;
            _classTypeService = classTypeService;
            _instructorService = instructorService;
            _bookingService = bookingService;
        }

        public async Task<IActionResult> Index()
        {
            var classes = await _fitnessClassService.GetAllAsync();
            return View(classes);
        }

        public async Task<IActionResult> Details(int id)
        {
            var fitnessClass = await _fitnessClassService.GetByIdAsync(id);
            if (fitnessClass == null)
            {
                return NotFound();
            }

            ViewBag.Participants = await _bookingService.GetByFitnessClassIdAsync(id);
            return View(fitnessClass);
        }

        [HttpPost]
        public async Task<IActionResult> CheckIn(int bookingId, int fitnessClassId, bool isCheckedIn)
        {
            await _bookingService.CheckInMemberAsync(bookingId, isCheckedIn);
            return RedirectToAction(nameof(Details), new { id = fitnessClassId });
        }

        public async Task<IActionResult> Create()
        {
            await LoadDropdownsAsync();

            var model = new FitnessClassDTO
            {
                StartTime = DateTime.Today.AddDays(1).AddHours(17),
                EndTime = DateTime.Today.AddDays(1).AddHours(18),
                MaxCapacity = 20
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(FitnessClassDTO dto)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(dto);
            }

            try
            {
                await _fitnessClassService.CreateAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadDropdownsAsync();
                return View(dto);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var fitnessClass = await _fitnessClassService.GetByIdAsync(id);
            if (fitnessClass == null)
            {
                return NotFound();
            }

            await LoadDropdownsAsync();
            return View(fitnessClass);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, FitnessClassDTO dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return View(dto);
            }

            try
            {
                await _fitnessClassService.UpdateAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await LoadDropdownsAsync();
                return View(dto);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _fitnessClassService.DeleteAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task LoadDropdownsAsync()
        {
            var classTypes = await _classTypeService.GetAllAsync();
            var activeInstructors = await _instructorService.GetActiveAsync();

            ViewBag.ClassTypes = new SelectList(classTypes, "Id", "Name");
            ViewBag.Instructors = new SelectList(activeInstructors, "Id", "Name");
        }
    }
}