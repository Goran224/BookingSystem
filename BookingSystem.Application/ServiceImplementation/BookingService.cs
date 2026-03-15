using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces.Repositories;
using BookingSystem.Application.Interfaces.Services;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;

namespace BookingSystem.Application.ServiceImplementation
{
    public class BookingService : IBookingService
    {
        private readonly InMemoryDataStore _store;

        public BookingService(InMemoryDataStore store)
        {
            _store = store;
        }

        public Task<BookingResponse> BookAsync(BookingRequest request)
        {
            if (!_store.Options.TryGetValue(request.OptionCode, out var option))
                throw new Exception("Option not found");

            var random = new Random();

            var booking = new Booking
            {
                BookingCode = Guid.NewGuid().ToString(),
                BookingTime = DateTime.UtcNow,
                SleepTime = random.Next(30, 60),
                Option = option,
                IsLastMinute = option.FlightCode == ""
            };

            _store.Bookings.TryAdd(booking.BookingCode, booking);

            return Task.FromResult(new BookingResponse
            {
                BookingCode = booking.BookingCode,
                BookingTime = booking.BookingTime
            });
        }

        public Task<CheckStatusResponse> CheckStatusAsync(CheckStatusRequest request)
        {
            if (!_store.Bookings.TryGetValue(request.BookingCode, out var booking))
            {
                throw new Exception("Booking not found");
            }

            var completionTime = booking.BookingTime.AddSeconds(booking.SleepTime);

            BookingStatusEnum status;

            if (DateTime.UtcNow < completionTime)
            {
                status = BookingStatusEnum.Pending;
            }
            else
            {
                status = booking.IsLastMinute? BookingStatusEnum.Failed : BookingStatusEnum.Success;
            }

            return Task.FromResult(new CheckStatusResponse
            {
                Status = status
            });
        }
    }
}
