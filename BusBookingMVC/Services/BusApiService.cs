
using System.Net.Http.Json;
using BusBookingMVC.Models;

namespace BusBookingMVC.Services
{
    public class BusApiService
    {
        private readonly HttpClient _httpClient;

        public BusApiService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("BusBookingAPI");
        }

        public async Task<List<Bus>> GetAllBuses()
        {
            var buses = await _httpClient.GetFromJsonAsync<List<Bus>>("api/Buses");

            return buses ?? new List<Bus>();
        }
        public async Task<List<Bus>> SearchBuses(
    string source,
    string destination,
    DateTime journeyDate)
        {
            var url = $"api/Buses/search?source={Uri.EscapeDataString(source)}" +
                      $"&destination={Uri.EscapeDataString(destination)}" +
                      $"&journeyDate={journeyDate:yyyy-MM-dd}";

            var buses = await _httpClient.GetFromJsonAsync<List<Bus>>(url);

            return buses ?? new List<Bus>();
        }
        public async Task<List<int>> GetAvailableSeats(int busId)
        {
            var seats = await _httpClient.GetFromJsonAsync<List<int>>(
                $"api/Buses/{busId}/available-seats"
            );

            return seats ?? new List<int>();
        }
        public async Task<bool> CreateBooking(PassengerDetails passenger)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/Bookings",
                passenger
            );

            return response.IsSuccessStatusCode;
        }
        public async Task<List<Booking>> GetAllBookings()
        {
            var bookings = await _httpClient.GetFromJsonAsync<List<Booking>>(
                "api/Bookings");

            return bookings ?? new List<Booking>();
        }
        public async Task<bool> CancelBooking(int bookingId)
        {
            var response = await _httpClient.DeleteAsync(
                $"api/Bookings/{bookingId}");

            return response.IsSuccessStatusCode;
        }
        public async Task<List<Seat>> GetSeats(int busId)
        {
            var seats = await _httpClient.GetFromJsonAsync<List<Seat>>(
                $"api/Buses/{busId}/seats");

            return seats ?? new List<Seat>();
        }
        public async Task<bool> CreateMultipleBooking(MultipleBooking passenger)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/Bookings/multiple",
                passenger);

            return response.IsSuccessStatusCode;
        }
    }
}
