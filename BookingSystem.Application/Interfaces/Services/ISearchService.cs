using BookingSystem.Application.DTOs;

namespace BookingSystem.Application.Interfaces.Services
{
    public interface ISearchService
    {
        Task<SearchResponse> SearchAsync(SearchRequest request);
    }
}
