using BookingSystem.Application.DTOs;
using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Strategies
{
    public interface ISearchStrategy
    {
        Task<List<Option>> SearchAsync(SearchRequest request);
    }
}
