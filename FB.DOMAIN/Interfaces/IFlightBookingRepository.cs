using FB.DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FB.DOMAIN.Interfaces
{
    public interface IFlightBookingRepository
    {
        // Flight
        List<Flight> GetAllFlights();
        Flight? GetFlightById(int id);
        void AddFlight(Flight flight);
        void UpdateFlight(Flight flight);
        void DeleteFlight(Flight flight);

        // Booking
        List<Booking> GetAllBookings();
        Booking? GetBookingById(int id);
        void AddBooking(Booking booking);
        void UpdateBooking(Booking booking);
        void DeleteBooking(Booking booking);

        // Save
        void Save();
    }
}
