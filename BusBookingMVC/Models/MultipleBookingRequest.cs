namespace BusBookingAPI.Models
{
    public class MultipleBookingRequest
    {
        public int BusId { get; set; }

        public List<int> SeatNumbers { get; set; } = new List<int>();

        public string PassengerName { get; set; }
    }
}