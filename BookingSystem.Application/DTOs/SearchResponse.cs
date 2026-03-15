using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.DTOs
{
    public class SearchResponse
    {
        public List<Option> Options { get; set; }
    }
}
