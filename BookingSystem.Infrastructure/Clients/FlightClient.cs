namespace BookingSystem.Infrastructure.Clients
{
    using BookingSystem.Application.DTOs;
    using BookingSystem.Application.Interfaces.Clients;
    using System.Text.Json;

    public class FlightClient : IFlightClient
    {
        private readonly HttpClient _httpClient;

        public FlightClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<FlightResponseDto>> SearchFlights(string departure, string arrival)
        {
            var response = await _httpClient.GetAsync($"SearchFlights?departureAirport={departure}&arrivalAirport={arrival}");

            var json = await response.Content.ReadAsStringAsync();

            if (!string.IsNullOrWhiteSpace(json))
            {
                try
                {
                    var res = JsonSerializer.Deserialize<List<FlightResponseDto>>(json);

                    return res ?? new List<FlightResponseDto>();
                }
                catch (JsonException ex)
                {
                    Console.WriteLine($"JSON deserialization error: {ex.Message}");
                }
            }
            return new List<FlightResponseDto>();
        }
    }
}
