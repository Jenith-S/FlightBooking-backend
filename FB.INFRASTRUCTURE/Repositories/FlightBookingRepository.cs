using FB.DOMAIN.Entities;
using FB.DOMAIN.Interfaces;
using FB.INFRASTRUCTURE.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FB.INFRASTRUCTURE.Repositories
{
    public class FlightBookingRepository : IFlightBookingRepository
    {
        private readonly AppDbContext dbcontext;

        public FlightBookingRepository(AppDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        // ---------- Flight ----------
        public List<Flight> GetAllFlights()
        {
            return dbcontext.Flights.ToList();
        }

        public Flight? GetFlightById(int id)
        {
            return dbcontext.Flights.Find(id);
        }

        public void AddFlight(Flight flight)
        {
            dbcontext.Flights.Add(flight);
        }

        public void UpdateFlight(Flight flight)
        {
            dbcontext.Flights.Update(flight);
        }

        public void DeleteFlight(Flight flight)
        {
            dbcontext.Flights.Remove(flight);
        }

        // ---------- Booking ----------
        public List<Booking> GetAllBookings()
        {
            return dbcontext.Bookings.ToList();
        }

        public Booking? GetBookingById(int id)
        {
            return dbcontext.Bookings.Find(id);
        }

        public void AddBooking(Booking booking)
        {
            dbcontext.Bookings.Add(booking);
        }

        public void UpdateBooking(Booking booking)
        {
            dbcontext.Bookings.Update(booking);
        }

        public void DeleteBooking(Booking booking)
        {
            dbcontext.Bookings.Remove(booking);
        }

        // ---------- Save ----------
        public void Save()
        {
            dbcontext.SaveChanges();
        }
    }
}
