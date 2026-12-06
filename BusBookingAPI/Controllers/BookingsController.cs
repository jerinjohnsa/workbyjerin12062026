
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BusBookingAPI.Data;
using BusBookingAPI.Models;

namespace BusBookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BookingsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBooking(Booking booking)
        {
            var bus = await _context.Buses
                .FindAsync(booking.BusId);

            if (bus == null)
            {
                return NotFound("Bus not found");
            }
            if (booking.SeatNumber < 1 || booking.SeatNumber > bus.TotalSeats)
            {
                return BadRequest("Invalid seat number");
            }
            if (bus.JourneyDate.Date < DateTime.Today)
            {
                return BadRequest("Cannot book a bus for a past date");
            }

            var seatExists = await _context.Bookings
                .AnyAsync(b => b.BusId == booking.BusId &&
                               b.SeatNumber == booking.SeatNumber);

            if (seatExists)
            {
                return BadRequest("Seat already booked");
            }

            booking.BookingDate = DateTime.Now;

            _context.Bookings.Add(booking);

            await _context.SaveChangesAsync();

            return Ok(booking);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllBookings()
        {
            var bookings = await _context.Bookings.ToListAsync();

            return Ok(bookings);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelBooking(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
            {
                return NotFound("Booking not found");
            }

            _context.Bookings.Remove(booking);

            await _context.SaveChangesAsync();

            return Ok("Booking cancelled successfully");
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookingById(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);

            if (booking == null)
            {
                return NotFound("Booking not found");
            }

            return Ok(booking);
        }

        [HttpPost("multiple")]
        public async Task<IActionResult> CreateMultipleBooking(
            MultipleBookingRequest request)
        {
            var bus = await _context.Buses.FindAsync(request.BusId);

            if (bus == null)
                return NotFound("Bus not found");

            if (bus.JourneyDate.Date < DateTime.Today)
                return BadRequest("Cannot book a bus for a past date");

            if (string.IsNullOrWhiteSpace(request.PassengerName))
                return BadRequest("Passenger name is required");

            if (request.SeatNumbers == null || !request.SeatNumbers.Any())
                return BadRequest("Please select at least one seat");

            if (request.SeatNumbers.Any(s => s < 1 || s > bus.TotalSeats))
                return BadRequest("Invalid seat number");

            if (request.SeatNumbers.Distinct().Count() != request.SeatNumbers.Count)
                return BadRequest("Duplicate seat numbers in request");

            var alreadyBooked = await _context.Bookings
                .AnyAsync(b =>
                    b.BusId == request.BusId &&
                    request.SeatNumbers.Contains(b.SeatNumber));

            if (alreadyBooked)
                return BadRequest("One or more seats are already booked");

            var bookings = request.SeatNumbers.Select(seat => new Booking
            {
                BusId = request.BusId,
                SeatNumber = seat,
                PassengerName = request.PassengerName,
                BookingDate = DateTime.Now
            }).ToList();

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                _context.Bookings.AddRange(bookings);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(bookings);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

    }
}
