using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartGym.Application.Models.Trainer;

namespace SmartGym.Application.Interfaces
{
    public interface ITrainerService
    {
        Task<TrainerDTO> CreateTrainerAsync(CreateTrainerDTO dto);
        Task<IEnumerable<TrainerDTO>> GetAllTrainersAsync();
        Task<TrainerDTO?> GetTrainerByIdAsync(Guid id);
        Task<bool> DeleteTrainerAsync(Guid id);
        Task<TrainerDTO?> UpdateTrainerAsync(Guid id, UpdateTrainerDTO dto);
        Task<bool> ChangeTrainerStatusAsync(Guid id, bool isActive);
    }
}
