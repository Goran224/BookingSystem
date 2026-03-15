using System.Text.Json.Serialization;

namespace BookingSystem.Application.DTOs
{
    public class FlightResponseDto
    {
        [JsonPropertyName("flightCode")]
        public int FlightCode { get; set; }

        [JsonPropertyName("flightNumber")]
        public string FlightNumber { get; set; } = string.Empty;

        [JsonPropertyName("departureAirport")]
        public string DepartureAirport { get; set; } = string.Empty;

        [JsonPropertyName("arrivalAirport")]
        public string ArrivalAirport { get; set; } = string.Empty;
    }
}
