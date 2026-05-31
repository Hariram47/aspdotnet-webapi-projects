using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartGym.Application.Models.Member;

namespace SmartGym.Application.Interfaces
{
    public interface IMemberService
    {
        Task<List<MemberDTO>> GetAllMembersAsync();
        Task<MemberDTO> GetMemberByIdAsync(Guid id);
        Task<MemberDTO> CreateMemberAsync(CreateMemberRequest member);
        Task<MemberDTO> UpdateMemberAsync(Guid id, UpdateMemberRequest member);
        Task<bool> DeleteMemberAsync(Guid id);
    }
}
