using BookingSystem.Application.Interfaces.Repositories;
using BookingSystem.Domain.Entities;
using System.Collections.Concurrent;

namespace BookingSystem.Infrastructure.Storage
{
    public class MemoryDataStore : InMemoryDataStore
    {
        public ConcurrentDictionary<string, Option> Options { get; } = new();

        public ConcurrentDictionary<string, Booking> Bookings { get; } = new();
    }
}
