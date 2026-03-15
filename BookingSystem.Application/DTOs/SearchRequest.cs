namespace BookingSystem.Application.DTOs
{
    public class SearchRequest
    {
            public required string Destination { get; set; }

            public string? DepartureAirport { get; set; }

            public required DateTime FromDate { get; set; }

            public required DateTime ToDate { get; set; }
        
    }
}
