using CyberCafe.API.Data;
using CyberCafe.API.DTOs;
using CyberCafe.API.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CyberCafe.API.Services
{
    public class BookingService
    {
        private readonly AppDbContext _context;

        public BookingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<BookingResponseDto> CreateBookingAsync(int userId, CreateBookingDto dto)
        {
            var zone = await _context.Zones.FindAsync(dto.ZoneId);
            if (zone == null)
                throw new Exception("Zone not found");

            bool isAvailable = await CheckAvailabilityAsync(dto.ZoneId, dto.StartTime, dto.EndTime);
            if (!isAvailable)
                throw new Exception("Zone is not available for the selected time");

            if (dto.StartTime >= dto.EndTime)
                throw new Exception("End time must be after start time");

            double hours = (dto.EndTime - dto.StartTime).TotalHours;
            decimal totalPrice = (decimal)hours * zone.PricePerHour;

            var booking = new Booking
            {
                UserId = userId,
                ZoneId = dto.ZoneId,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                TotalPrice = totalPrice,
                Status = "Active"
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            await _context.Entry(booking).Reference(b => b.User).LoadAsync();
            await _context.Entry(booking).Reference(b => b.Zone).LoadAsync();

            return new BookingResponseDto
            {
                Id = booking.Id,
                Username = booking.User.Username,
                ZoneName = booking.Zone.Name,
                ZoneType = booking.Zone.ZoneType,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status,
                CreatedAt = booking.CreatedAt
            };
        }

        public async Task<bool> CheckAvailabilityAsync(int zoneId, DateTime start, DateTime end)
        {
            var conflictingBookings = await _context.Bookings
                .Where(b =>
                    b.ZoneId == zoneId &&
                    b.Status == "Active" &&
                    b.StartTime < end &&
                    b.EndTime > start
                )
                .AnyAsync();

            return !conflictingBookings;
        }

        public async Task<List<BookingResponseDto>> GetUserBookingsAsync(int userId)
        {
            var bookings = await _context.Bookings
                .Include(b => b.Zone)
                .Include(b => b.User)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return bookings.Select(b => new BookingResponseDto
            {
                Id = b.Id,
                Username = b.User.Username,
                ZoneName = b.Zone.Name,
                ZoneType = b.Zone.ZoneType,
                StartTime = b.StartTime,
                EndTime = b.EndTime,
                TotalPrice = b.TotalPrice,
                Status = b.Status,
                CreatedAt = b.CreatedAt
            }).ToList();
        }

        public async Task CancelBookingAsync(int bookingId, int userId)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);

            if (booking == null)
                throw new Exception("Booking not found");

            if (booking.UserId != userId)
                throw new Exception("You can only cancel your own bookings");

            booking.Status = "Cancelled";
            booking.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
    }
}