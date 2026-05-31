using Microsoft.AspNetCore.Mvc;
using SmartGym.Application.Interfaces;
using SmartGym.Application.Models.Member;

namespace SmartGym.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet("members")]
        public async Task<IActionResult> GetAllMembers()
        {
            var members = await _memberService.GetAllMembersAsync();
            return Ok(members);
        }

        [HttpGet("members/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var member = await _memberService.GetMemberByIdAsync(id);
            if (member == null) return NotFound();
            return Ok(member);
        }

        [HttpPost("members")]
        public async Task<IActionResult> CreateMember([FromBody] CreateMemberRequest memberDTO)
        {
            if (memberDTO == null)
            {
                return BadRequest("Member data is required.");
            }

            var createdMember = await _memberService.CreateMemberAsync(memberDTO);
            return CreatedAtAction(nameof(Get), new { id = createdMember.Id }, createdMember);
        }

        [HttpPut("members/{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateMemberRequest dto)
        {
            var member = await _memberService.UpdateMemberAsync(id, dto);
            if (member == null) return NotFound();
            return Ok();
        }

        [HttpDelete("members/{id}")]
        public async Task<IActionResult> DeleteMember(Guid id)
        {
            var result = await _memberService.DeleteMemberAsync(id);
            if (result)
            {
                return NoContent();
            }

            return NotFound($"Member with ID {id} not found.");
        }
    }
}
