using BookingSystem.Application.DTOs;

namespace BookingSystem.Application.Interfaces.Clients
{
    public interface IHotelClient
    {
        Task<List<HotelResponseDto>> SearchHotels(string destination);
    }
}
