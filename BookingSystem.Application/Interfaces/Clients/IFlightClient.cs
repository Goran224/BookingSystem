using BookingSystem.Application.DTOs;

namespace BookingSystem.Application.Interfaces.Clients
{
    public interface IFlightClient
    {
        Task<List<FlightResponseDto>> SearchFlights(string departure, string arrival);
    }
}
