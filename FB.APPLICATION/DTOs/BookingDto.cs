using System;
using System.Collections.Generic;
using System.Text;

namespace FB.APPLICATION.DTOs
{
    public class BookingDto
    {
        public int Id { get; set; }
        public string PassengerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int FlightId { get; set; }
        public int SeatsBooked { get; set; }
        public decimal TotalAmount { get; set; }     // set by the server
        public DateTime BookingDate { get; set; }    // set by the server
        public string Status { get; set; } = string.Empty;
    }
}
