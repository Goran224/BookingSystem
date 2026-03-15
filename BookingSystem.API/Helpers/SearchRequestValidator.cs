using BookingSystem.Application.DTOs;

namespace BookingSystem.API.Helpers
{
    public static class SearchRequestValidator
    {
        public static void Validate(SearchRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Destination))
            {
                throw new ArgumentException("Destination is required.");
            }

            if (request.FromDate.Date < DateTime.UtcNow.Date)
            {
                throw new ArgumentException("FromDate cannot be in the past.");
            }
                
            if (request.ToDate.Date < request.FromDate.Date)
            {
                throw new ArgumentException("To Date cannot be earlier than FromDate.");
            }        
        }
    }
}
