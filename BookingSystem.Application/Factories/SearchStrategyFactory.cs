using BookingSystem.Application.DTOs;
using BookingSystem.Application.Strategies;

namespace BookingSystem.Application.Factories
{
    public class SearchStrategyFactory
    {
        private readonly IEnumerable<ISearchStrategy> _strategies;

        public SearchStrategyFactory(IEnumerable<ISearchStrategy> strategies)
        {
            _strategies = strategies;
        }

        public ISearchStrategy Resolve(SearchRequest request)
        {

            if (request.FromDate <= DateTime.UtcNow.AddDays(45))
            {
                return _strategies.First(x => x is LastMinuteStrategy);
            }

            if (string.IsNullOrEmpty(request.DepartureAirport))
            {
                return _strategies.First(x => x is HotelOnlyStrategy);
            }
            else
            {
                return _strategies.First(x => x is HotelAndFlightStrategy);
            }

        }
    }
}
