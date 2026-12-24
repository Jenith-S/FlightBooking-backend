using AutoMapper;
using FB.APPLICATION.DTOs;
using FB.DOMAIN.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FB.APPLICATION.Mapper
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            CreateMap<Flight, FlightDto>()
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.AvailableSeats, opt => opt.Ignore());

            CreateMap<Booking, BookingDto>()
                .ReverseMap()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.TotalAmount, opt => opt.Ignore())
                .ForMember(dest => dest.BookingDate, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore());
        }
    }
}
