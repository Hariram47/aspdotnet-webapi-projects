using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartGym.Domain.Enums;

namespace SmartGym.Domain.Entities
{
    public class SessionBooking
    {
        public Guid Id { get; set; }
        public Guid TrainerId { get; set; }
        public Guid MemberId { get; set; }
        public DateTime SessionDate { get; set; }
        public string SessionType { get; set; } = string.Empty;
        public SessionStatus Status { get; set; } = SessionStatus.Scheduled;

        public Trainer? Trainer { get; set; }
        public Member? Member { get; set; }
    }
}
