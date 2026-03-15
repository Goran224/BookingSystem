using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces.Clients;
using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Strategies
{
    public class LastMinuteStrategy : ISearchStrategy
    {
        private readonly IHotelClient _hotelClient;

        public LastMinuteStrategy(IHotelClient hotelClient)
        {
            _hotelClient = hotelClient;
        }

        public async Task<List<Option>> SearchAsync(SearchRequest request)
        {
            var hotels = await _hotelClient.SearchHotels(request.Destination);

            var options = new List<Option>();
            var rnd = new Random();

            foreach (var hotel in hotels)
            {
                options.Add(new Option
                {
                    OptionCode = Guid.NewGuid().ToString(),
                    HotelCode = hotel.HotelCode.ToString(),
                    FlightCode = string.Empty,
                    ArrivalAirport = request.Destination,
                    Price = rnd.Next(50, 100)
                });
            }

            return options;
        }
    }
}

