using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartGym.Domain.Entities;
using SmartGym.Domain.Enums;
using SmartGym.Application.Interfaces;
using SmartGym.Application.Models.SessionBooking;
using SmartGym.Infrastructure.Data;

namespace SmartGym.Infrastructure.Services
{
    public class SessionBookingService : ISessionBookingService
    {
        private readonly SmartGymDbContext _context;
        private readonly IMapper _mapper;
        public SessionBookingService(SmartGymDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        async Task<SessionBookingDTO> ISessionBookingService.CreateSessionBookingAsync(CreateSessionBookingDTO booking)
        {
            var newBooking = _mapper.Map<SessionBooking>(booking);
            newBooking.Id = Guid.NewGuid();
            newBooking.Status = SessionStatus.Scheduled;
            _context.SessionBookings.Add(newBooking);
            await _context.SaveChangesAsync();
            return _mapper.Map<SessionBookingDTO>(newBooking);
        }

        async Task<bool> ISessionBookingService.DeleteSessionBookingAsync(Guid id)
        {
            var booking = await _context.SessionBookings.FindAsync(id);
            if (booking == null)
                return false;
            _context.SessionBookings.Remove(booking);
            await _context.SaveChangesAsync();
            return true;
        }

        async Task<List<SessionBookingDTO>> ISessionBookingService.GetAllSessionBookingsAsync()
        {
            var bookings = await _context.SessionBookings
                .Select(s => new SessionBookingDTO
                {
                    Id = s.Id,
                    MemberName = s.Member!.FullName,
                    TrainerName = s.Trainer!.Name,
                    SessionDate = s.SessionDate,
                    Status = s.Status,
                    SessionType = s.SessionType
                })
                .ToListAsync();

            return _mapper.Map<List<SessionBookingDTO>>(bookings);
        }

        async Task<SessionBookingDTO?> ISessionBookingService.GetSessionBookingByIdAsync(Guid id)
        {
            var booking = await _context.SessionBookings
                .Where(s => s.Id == id)
                .Select(s => new SessionBookingDTO
                {
                    Id = s.Id,
                    MemberName = s.Member!.FullName,
                    TrainerName = s.Trainer!.Name,
                    SessionDate = s.SessionDate,
                    Status = s.Status,
                    SessionType = s.SessionType
                })
                .FirstOrDefaultAsync();

            if (booking == null)
                return null;

            return booking;
        }

        async Task<SessionBookingDTO?> ISessionBookingService.UpdateSessionBookingAsync(Guid id, UpdateSessionBookingDTO booking)
        {
            var existingBooking = await _context.SessionBookings.FindAsync(id);
            if (existingBooking == null)
                return null;
            _mapper.Map(booking, existingBooking);
            _context.SessionBookings.Update(existingBooking);
            await _context.SaveChangesAsync();
            return _mapper.Map<SessionBookingDTO>(existingBooking);
        }

        async Task<bool> ISessionBookingService.UpdateSessionStatusAsync(UpdateSessionStatusDTO updateStatus)
        {
            var existingBooking = await _context.SessionBookings.FindAsync(updateStatus.SessionBookingId);
            if (existingBooking == null)
                return false;
            existingBooking.Status = updateStatus.Status;
            _context.SessionBookings.Update(existingBooking);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
