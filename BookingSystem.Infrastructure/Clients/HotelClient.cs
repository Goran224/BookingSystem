using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces.Clients;
using System.Text.Json;

namespace BookingSystem.Infrastructure.Clients
{
    public class HotelClient : IHotelClient
    {
        private readonly HttpClient _httpClient;

        public HotelClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<HotelResponseDto>> SearchHotels(string destination)
        {
            var response = await _httpClient.GetAsync($"SearchHotels?destinationCode={destination}");

            var json = await response.Content.ReadAsStringAsync();

            if (!string.IsNullOrWhiteSpace(json))
            {
                try
                {
                    var res = JsonSerializer.Deserialize<List<HotelResponseDto>>(json);

                    return res ?? new List<HotelResponseDto>();
                }
                catch (JsonException ex)
                {
                    Console.WriteLine($"JSON deserialization error: {ex.Message}");
                }
            }
            return new List<HotelResponseDto>();
        }
    }
}
