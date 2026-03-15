using BookingSystem.Application.DTOs;

namespace BookingSystem.Application.Interfaces.Services
{
    public interface IBookingService
    {
        Task<BookingResponse> BookAsync(BookingRequest request);

        Task<CheckStatusResponse> CheckStatusAsync(CheckStatusRequest request);
    }
}
