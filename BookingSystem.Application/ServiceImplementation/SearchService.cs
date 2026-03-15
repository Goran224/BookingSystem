using BookingSystem.Application.DTOs;
using BookingSystem.Application.Factories;
using BookingSystem.Application.Interfaces.Repositories;
using BookingSystem.Application.Interfaces.Services;

namespace BookingSystem.Application.ServiceImplementation
{
    public class SearchService : ISearchService
    {
        private readonly SearchStrategyFactory _factory;
        private readonly InMemoryDataStore _store;

        public SearchService(SearchStrategyFactory factory, InMemoryDataStore store)
        {
            _factory = factory;
            _store = store;
        }

        public async Task<SearchResponse> SearchAsync(SearchRequest request)
        {
            var strategy = _factory.Resolve(request);

            var options = await strategy.SearchAsync(request);

            foreach (var option in options)
            {
                _store.Options.TryAdd(option.OptionCode, option);
            }

            return new SearchResponse
            {
                Options = options
            };
        }
    }
}
