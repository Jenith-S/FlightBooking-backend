using FB.APPLICATION.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace FB.APPLICATION.Interfaces
{
    public interface IFlightBookingService
    {
        // Flight
        List<FlightDto> GetAllFlights();
        FlightDto GetFlightById(int id);
        FlightDto CreateFlight(FlightDto flightDto);
        FlightDto UpdateFlight(int id, FlightDto flightDto);
        void DeleteFlight(int id);

        // Booking
        List<BookingDto> GetAllBookings();
        BookingDto GetBookingById(int id);
        BookingDto CreateBooking(BookingDto bookingDto);
        BookingDto UpdateBooking(int id, BookingDto bookingDto);
        void CancelBooking(int id);
    }
}
