namespace BusBookingMVC.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int BusId { get; set; }
        public string PassengerName { get; set; }
        public int SeatNumber { get; set; }
        public DateTime BookingDate { get; set; }
    }
}