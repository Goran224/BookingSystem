namespace BookingSystem.Domain.Entities
{
    public class Option
    {
        public required string OptionCode { get; set; }
        public required string HotelCode { get; set; }
        public string FlightCode { get; set; } = string.Empty;
        public string ArrivalAirport { get; set; } = string.Empty;
        public double Price { get; set; }

    }
}
