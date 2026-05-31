using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartGym.Domain.Enums;

namespace SmartGym.Application.Models.SessionBooking
{
    public class UpdateSessionStatusDTO
    {
        public Guid SessionBookingId { get; set; }
        public SessionStatus Status { get; set; }
    }
}
