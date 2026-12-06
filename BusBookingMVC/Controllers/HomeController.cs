
using BusBookingMVC.Models;
using BusBookingMVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace BusBookingMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly BusApiService _busApiService;

        public HomeController(BusApiService busApiService)
        {
            _busApiService = busApiService;
        }

        public async Task<IActionResult> Index()
        {
            var buses = await _busApiService.GetAllBuses();

            return View(buses);
        }
        [HttpGet]
        public async Task<IActionResult> Search(
    string source,
    string destination,
    DateTime journeyDate)
        {
            var buses = await _busApiService.SearchBuses(
                source,
                destination,
                journeyDate
            );

            return View("Index", buses);
        }
        [HttpGet]
        public async Task<IActionResult> SelectSeats(int busId)
        {
            var seats = await _busApiService.GetSeats(busId);

            ViewBag.BusId = busId;

            return View(seats);
        }
        [HttpGet]
        public IActionResult PassengerDetails(int busId, string seatNumbers)
        {
            if (string.IsNullOrWhiteSpace(seatNumbers))
                return RedirectToAction("SelectSeats", new { busId });

            var selectedSeats = seatNumbers
                .Split(',')
                .Select(int.Parse)
                .ToList();

            var passenger = new MultipleBooking
            {
                BusId = busId,
                SeatNumbers = selectedSeats
            };

            return View(passenger);
        }
        [HttpPost]
        public async Task<IActionResult> PassengerDetails(MultipleBooking passenger)
        {
            if (passenger.SeatNumbers == null || !passenger.SeatNumbers.Any())
            {
                ViewBag.Error = "Please select at least one seat.";
                return View(passenger);
            }

            var result = await _busApiService.CreateMultipleBooking(passenger);

            if (result)
            {
                return View("BookingConfirmation", passenger);
            }

            ViewBag.Error = "Booking failed. One or more seats may already be booked.";
            return View(passenger);
        }
        public async Task<IActionResult> BookingHistory()
        {
            var bookings = await _busApiService.GetAllBookings();

            return View(bookings);
        }
        [HttpPost]
        public async Task<IActionResult> CancelBooking(int bookingId)
        {
            var result = await _busApiService.CancelBooking(bookingId);

            if (!result)
            {
                TempData["Error"] = "Unable to cancel booking.";
            }
            else
            {
                TempData["Success"] = "Booking cancelled successfully.";
            }

            return RedirectToAction("BookingHistory");
        }

    }
}
