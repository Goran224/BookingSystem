using BookingSystem.API.Attributes;
using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [ApiKey]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpPost]
        public async Task<ActionResult<BookingResponse>> Book([FromBody] BookingRequest request)
        {
            try
            {
                var result = await _bookingService.BookAsync(request);
                return Ok(result);
            }
            catch(Exception ex)
            {
                return BadRequest();
            }

        }

        [HttpGet("status")]
        public async Task<ActionResult<CheckStatusResponse>> CheckStatus([FromQuery] string bookingCode)
        {
            try
            {
                if (string.IsNullOrEmpty(bookingCode))
                {
                    return BadRequest("Booking code is required.");
                }

                var bookingRequest = new CheckStatusRequest { BookingCode = bookingCode };

                var result = await _bookingService.CheckStatusAsync(bookingRequest);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest();
            }

        }
    }
}
