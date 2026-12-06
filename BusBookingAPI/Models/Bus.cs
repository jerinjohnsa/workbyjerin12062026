namespace BusBookingAPI.Models
{
    public class Bus
    {
        public int Id { get; set; }

        public string BusName { get; set; }

        public string Source { get; set; }

        public string Destination { get; set; }

        public DateTime JourneyDate { get; set; }

        public decimal Price { get; set; }

        public int TotalSeats { get; set; }
    }
}