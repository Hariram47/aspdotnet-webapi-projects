using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartGym.Application.Models.Trainer
{
    public class TrainerDTO : CreateTrainerDTO
    {
        public Guid Id { get; set; }
        public bool IsActive { get; set; }
    }
}
