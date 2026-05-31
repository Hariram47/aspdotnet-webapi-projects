using Microsoft.AspNetCore.Mvc;
using SmartGym.Application.Interfaces;
using SmartGym.Application.Models.SessionBooking;

namespace SmartGym.API.Controllers
{
    [Route("api/[controller]")]
    public class SessionBookingController : ControllerBase
    {
        private readonly ISessionBookingService _sessionBookingService;
        public SessionBookingController(ISessionBookingService sessionBookingService)
        {
            _sessionBookingService = sessionBookingService;
        }

        [HttpGet("sessionbookings")]
        public async Task<IActionResult> GetAllSessionBookings()
        {
            var bookings = await _sessionBookingService.GetAllSessionBookingsAsync();
            return Ok(bookings);
        }

        [HttpGet("sessionbookings/{id}")]
        public async Task<IActionResult> GetSessionBookingById(Guid id)
        {
            var booking = await _sessionBookingService.GetSessionBookingByIdAsync(id);
            if (booking == null) return NotFound();
            return Ok(booking);
        }

        [HttpPost("sessionbookings")]
        public async Task<IActionResult> CreateSessionBooking([FromBody] CreateSessionBookingDTO bookingDTO)
        {
            if (bookingDTO == null)
            {
                return BadRequest("Session booking data is required.");
            }
            var createdBooking = await _sessionBookingService.CreateSessionBookingAsync(bookingDTO);
            return CreatedAtAction(nameof(GetSessionBookingById), new { id = createdBooking.Id }, createdBooking);
        }

        [HttpPut("sessionbookings/{id}")]
        public async Task<IActionResult> UpdateSessionBooking(Guid id, [FromBody] UpdateSessionBookingDTO bookingDTO)
        {
            if (bookingDTO == null)
            {
                return BadRequest("Session booking data is required.");
            }
            var updatedBooking = await _sessionBookingService.UpdateSessionBookingAsync(id, bookingDTO);
            if (updatedBooking == null) return NotFound();
            return Ok(updatedBooking);
        }

        [HttpDelete("sessionbookings/{id}")]
        public async Task<IActionResult> DeleteSessionBooking(Guid id)
        {
            var result = await _sessionBookingService.DeleteSessionBookingAsync(id);
            if (result)
            {
                return NoContent();
            }
            return NotFound($"Session booking with ID {id} not found.");
        }

        [HttpPut("sessionbookings/status")]
        public async Task<IActionResult> UpdateSessionStatus([FromBody] UpdateSessionStatusDTO updateStatus)
        {
            if (updateStatus == null)
            {
                return BadRequest("Update status data is required.");
            }
            var result = await _sessionBookingService.UpdateSessionStatusAsync(updateStatus);
            if (result)
            {
                return NoContent();
            }
            return NotFound($"Session booking with ID {updateStatus.SessionBookingId} not found.");
        }
    }
}
