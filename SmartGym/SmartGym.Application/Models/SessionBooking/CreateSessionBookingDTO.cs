using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartGym.Application.Models.SessionBooking
{
    public class CreateSessionBookingDTO
    {
        public Guid TrainerId { get; set; }
        public Guid MemberId { get; set; }
        public DateTime SessionDate { get; set; }
        public string SessionType { get; set; } = string.Empty;
    }
}
