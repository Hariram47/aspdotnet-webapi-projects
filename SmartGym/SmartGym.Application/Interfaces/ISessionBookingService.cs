using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartGym.Application.Models.SessionBooking;

namespace SmartGym.Application.Interfaces
{
    public interface ISessionBookingService
    {
        Task<List<SessionBookingDTO>> GetAllSessionBookingsAsync();
        Task<SessionBookingDTO?> GetSessionBookingByIdAsync(Guid id);
        Task<SessionBookingDTO> CreateSessionBookingAsync(CreateSessionBookingDTO booking);
        Task<SessionBookingDTO?> UpdateSessionBookingAsync(Guid id, UpdateSessionBookingDTO booking);
        Task<bool> DeleteSessionBookingAsync(Guid id);
        Task<bool> UpdateSessionStatusAsync(UpdateSessionStatusDTO updateStatus);
    }
}
