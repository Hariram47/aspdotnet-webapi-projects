using Microsoft.AspNetCore.Mvc;
using SmartGym.Application.Interfaces;
using SmartGym.Application.Models.Trainer;

namespace SmartGym.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrainerController : ControllerBase
    {
        private readonly ITrainerService _trainerService;
        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        [HttpGet("trainers")]
        public async Task<IActionResult> GetAllTrainers()
        {
            var trainers = await _trainerService.GetAllTrainersAsync();
            return Ok(trainers);
        }

        [HttpGet("trainers/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var trainer = await _trainerService.GetTrainerByIdAsync(id);
            if (trainer == null) return NotFound();
            return Ok(trainer);
        }

        [HttpPost("trainers")]
        public async Task<IActionResult> CreateTrainer([FromBody] CreateTrainerDTO trainerDTO)
        {
            if (trainerDTO == null)
                return BadRequest("Trainer data is required.");

            var createdTrainer = await _trainerService.CreateTrainerAsync(trainerDTO);
            return CreatedAtAction(nameof(Get), new { id = createdTrainer.Id }, createdTrainer);
        }

        [HttpPut("trainers/{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateTrainerDTO dto)
        {
            var trainer = await _trainerService.UpdateTrainerAsync(id, dto);
            if (trainer == null) return NotFound();
            return Ok(trainer);
        }

        [HttpDelete("trainers/{id}")]
        public async Task<IActionResult> DeleteTrainer(Guid id)
        {
            var result = await _trainerService.DeleteTrainerAsync(id);
            if (result)
                return NoContent();

            return NotFound($"Trainer with ID {id} not found.");
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> ChangeStatus(Guid id, bool isActive)
        {
            var result = await _trainerService.ChangeTrainerStatusAsync(id, isActive);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
