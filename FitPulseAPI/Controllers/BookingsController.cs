using BusinessLogic.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace FitPulseAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookingDTO>> GetById(int id)
        {
            var booking = await _bookingService.GetByIdAsync(id);

            if (booking == null)
            {
                return NotFound("Bookingen blev ikke fundet.");
            }
            else
            {
                return Ok(booking);
            }
        }

        [HttpGet("member/{memberId}")]
        public async Task<ActionResult<List<BookingDTO>>> GetByMember(int memberId)
        {
            var bookings = await _bookingService.GetByMemberIdAsync(memberId);
            return Ok(bookings);
        }

        [HttpPost]
        public async Task<ActionResult<BookingDTO>> BookClass([FromBody] CreateBookingDTO dto)
        {
            try
            {
                var created = await _bookingService.BookClassAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelBooking(int id)
        {
            try
            {
                await _bookingService.CancelBookingAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}