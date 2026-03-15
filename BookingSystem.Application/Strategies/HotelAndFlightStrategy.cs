using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces.Clients;
using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Strategies
{
    public class HotelAndFlightStrategy : ISearchStrategy
    {
        private readonly IHotelClient _hotelClient;
        private readonly IFlightClient _flightClient;

        public HotelAndFlightStrategy(
            IHotelClient hotelClient,
            IFlightClient flightClient)
        {
            _hotelClient = hotelClient;
            _flightClient = flightClient;
        }

        public async Task<List<Option>> SearchAsync(SearchRequest request)
        {
            var hotelsTask = _hotelClient.SearchHotels(request.Destination);
            var flightsTask = _flightClient.SearchFlights(request.DepartureAirport, request.Destination);
            var random = new Random();

            await Task.WhenAll(hotelsTask, flightsTask);

            var hotels = hotelsTask.Result;
            var flights = flightsTask.Result;

            var options = new List<Option>();

            foreach (var hotel in hotels)
            {
                foreach (var flight in flights)
                {
                    options.Add(new Option
                    {
                        OptionCode = Guid.NewGuid().ToString(),
                        HotelCode = hotel.HotelCode.ToString(),
                        FlightCode = flight.FlightNumber,
                        ArrivalAirport = flight.ArrivalAirport,
                        Price = random.Next(50, 100)
                    });
                }
            }

            return options;
        }
    }
}
