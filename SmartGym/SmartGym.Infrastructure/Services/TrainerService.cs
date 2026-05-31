using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartGym.Domain.Entities;
using SmartGym.Application.Interfaces;
using SmartGym.Application.Models.Trainer;
using SmartGym.Infrastructure.Data;

namespace SmartGym.Infrastructure.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly SmartGymDbContext _context;
        private readonly IMapper _mapper;
        public TrainerService(SmartGymDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        async Task<TrainerDTO> ITrainerService.CreateTrainerAsync(CreateTrainerDTO dto)
        {
            var trainer = _mapper.Map<Trainer>(dto);
            trainer.Id = Guid.NewGuid();
            trainer.IsActive = true;
            _context.Trainers.Add(trainer);
            await _context.SaveChangesAsync();
            return _mapper.Map<TrainerDTO>(trainer);
        }

        async Task<bool> ITrainerService.DeleteTrainerAsync(Guid id)
        {
            var trainer = await _context.Trainers.FindAsync(id);
            if (trainer == null)
                return false;

            _context.Trainers.Remove(trainer);
            await _context.SaveChangesAsync();
            return true;
        }

        async Task<IEnumerable<TrainerDTO>> ITrainerService.GetAllTrainersAsync()
        {
            var trainers = await _context.Trainers.Where(x => x.IsActive).ToListAsync();
            return _mapper.Map<List<TrainerDTO>>(trainers);
        }

        async Task<TrainerDTO?> ITrainerService.GetTrainerByIdAsync(Guid id)
        {
            var trainerEntity = await _context.Trainers.FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
            if (trainerEntity == null)
                return null;
            return _mapper.Map<TrainerDTO>(trainerEntity);
        }

        async Task<TrainerDTO?> ITrainerService.UpdateTrainerAsync(Guid id, UpdateTrainerDTO dto)
        {
            var trainer = await _context.Trainers.FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
            if (trainer == null)
                return null;

            _mapper.Map(dto, trainer);
            await _context.SaveChangesAsync();
            return _mapper.Map<TrainerDTO>(trainer);
        }

        async Task<bool> ITrainerService.ChangeTrainerStatusAsync(Guid id, bool isActive)
        {
            var trainer = await _context.Trainers.FindAsync(id);
            if (trainer == null)
                return false;
            trainer.IsActive = isActive;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
