
using System.ComponentModel.DataAnnotations;

namespace BusBookingAPI.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }

        public int BusId { get; set; }

        public string PassengerName { get; set; }

        public int SeatNumber { get; set; }

        public DateTime BookingDate { get; set; }
    }
}
