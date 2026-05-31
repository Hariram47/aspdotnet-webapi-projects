using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartGym.Domain.Enums;

namespace SmartGym.Application.Models.SessionBooking
{
    public class SessionBookingDTO
    {
        public Guid Id { get; set; }
        public string TrainerName { get; set; } = string.Empty;
        public string MemberName { get; set; } = string.Empty;
        public DateTime SessionDate { get; set; }
        public string SessionType { get; set; } = string.Empty;
        public SessionStatus Status { get; set; } = SessionStatus.Scheduled;
    }
}
