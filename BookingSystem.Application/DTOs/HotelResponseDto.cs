using System.Text.Json.Serialization;

namespace BookingSystem.Application.DTOs
{
    public class HotelResponseDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("hotelCode")]
        public int HotelCode { get; set; }

        [JsonPropertyName("hotelName")]
        public string HotelName { get; set; } = string.Empty;

        [JsonPropertyName("destinationCode")]
        public string DestinationCode { get; set; } = string.Empty;

        [JsonPropertyName("city")]
        public string City { get; set; } = string.Empty;
    }
}
