namespace BookingSystem.Domain.Entities
{
    public class Booking
    {
        public string BookingCode { get; set; }

        public DateTime BookingTime { get; set; }

        public int SleepTime { get; set; }

        public Option Option { get; set; }

        public bool IsLastMinute { get; set; }
    }
}
