using BookingSystem.Domain.Entities;
using System.Collections.Concurrent;

namespace BookingSystem.Application.Interfaces.Repositories
{
    public interface InMemoryDataStore
    {
        ConcurrentDictionary<string, Option> Options { get; }

        ConcurrentDictionary<string, Booking> Bookings { get; }
    }
}
