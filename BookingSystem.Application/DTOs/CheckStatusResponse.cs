using BookingSystem.Domain.Enums;

namespace BookingSystem.Application.DTOs
{
    public class CheckStatusResponse
    {
        public BookingStatusEnum Status { get; set; }
    }
}
