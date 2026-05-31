using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartGym.Domain.Entities;
using SmartGym.Application.Interfaces;
using SmartGym.Application.Models.Member;
using SmartGym.Infrastructure.Data;

namespace SmartGym.Infrastructure.Services
{
    public class MemberService : IMemberService
    {
        private readonly SmartGymDbContext _context;
        private readonly IMapper _mapper;
        public MemberService(SmartGymDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<MemberDTO> CreateMemberAsync(CreateMemberRequest memberCreateRequest)
        {
            var member = _mapper.Map<Member>(memberCreateRequest);
            member.Id = Guid.NewGuid();
            member.JoinedDate = DateTime.UtcNow;
            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return _mapper.Map<MemberDTO>(member);
        }

        public async Task<bool> DeleteMemberAsync(Guid id)
        {
            var member = await _context.Members.FindAsync(id);

            if (member == null)
                return false;

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<MemberDTO>> GetAllMembersAsync()
        {
            return await _context.Members
               .Select(m => new MemberDTO
               {
                   Id = m.Id,
                   FullName = m.FullName,
                   Gender = m.Gender,
                   DateOfBirth = m.DateOfBirth,
                   PhoneNumber = m.PhoneNumber,
                   Address = m.Address,
                   MembershipType = m.MembershipType,
                   JoinedDate = m.JoinedDate
               })
               .ToListAsync();
        }

        public async Task<MemberDTO> GetMemberByIdAsync(Guid id)
        {
            var member = await _context.Members.FindAsync(id);

            if (member == null)
                return null;

            return new MemberDTO
            {
                Id = member.Id,
                FullName = member.FullName,
                Gender = member.Gender,
                DateOfBirth = member.DateOfBirth,
                PhoneNumber = member.PhoneNumber,
                Address = member.Address,
                MembershipType = member.MembershipType,
                JoinedDate = member.JoinedDate
            };
        }

        public async Task<MemberDTO> UpdateMemberAsync(Guid id, UpdateMemberRequest memberUpdateRequest)
        {
            var existingMember = await _context.Members.FindAsync(id);
            if (existingMember == null)
                return null;

            _mapper.Map(memberUpdateRequest, existingMember);

            await _context.SaveChangesAsync();
            return _mapper.Map<MemberDTO>(existingMember);
        }
    }
}
