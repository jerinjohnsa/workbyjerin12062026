
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BusBookingAPI.Data;
using BusBookingAPI.Models;

namespace BusBookingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BusesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBuses()
        {
            var buses = await _context.Buses.ToListAsync();

            return Ok(buses);
        }

        [HttpPost]
        public async Task<IActionResult> AddBus(Bus bus)
        {
            _context.Buses.Add(bus);

            await _context.SaveChangesAsync();

            return Ok(bus);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchBuses(
            string source,
            string destination,
            DateTime journeyDate)
        {
            var buses = await _context.Buses
                .Where(b => b.Source.ToLower() == source.ToLower() &&
            b.Destination.ToLower() == destination.ToLower() &&
            b.JourneyDate.Date == journeyDate.Date)
                .ToListAsync();

            return Ok(buses);
        }

        [HttpGet("{id}/available-seats")]
        public async Task<IActionResult> GetAvailableSeats(int id)
        {
            var bus = await _context.Buses.FindAsync(id);

            if (bus == null)
            {
                return NotFound("Bus not found");
            }

            var bookedSeats = await _context.Bookings
                .Where(b => b.BusId == id)
                .Select(b => b.SeatNumber)
                .ToListAsync();

            var availableSeats = Enumerable.Range(1, bus.TotalSeats)
                .Except(bookedSeats)
                .ToList();

            return Ok(availableSeats);
        }

        [HttpGet("{id}/seats")]
        public async Task<IActionResult> GetSeats(int id)
        {
            var bus = await _context.Buses.FindAsync(id);

            if (bus == null)
                return NotFound("Bus not found");

            var bookedSeats = await _context.Bookings
                .Where(b => b.BusId == id)
                .Select(b => b.SeatNumber)
                .ToListAsync();

            var seats = Enumerable.Range(1, bus.TotalSeats)
                .Select(seat => new
                {
                    SeatNumber = seat,
                    IsBooked = bookedSeats.Contains(seat)
                })
                .ToList();

            return Ok(seats);
        }

    }
}
