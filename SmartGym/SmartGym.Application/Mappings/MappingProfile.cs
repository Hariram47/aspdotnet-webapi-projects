using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using SmartGym.Domain.Entities;
using SmartGym.Application.Models.SessionBooking;
using SmartGym.Application.Models.Trainer;
using SmartGym.Application.Models.Member;

namespace SmartGym.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Member, MemberDTO>().ReverseMap();
            CreateMap<CreateMemberRequest, Member>();
            CreateMap<UpdateMemberRequest, Member>();
            CreateMap<Trainer, TrainerDTO>().ReverseMap();
            CreateMap<CreateTrainerDTO, Trainer>();
            CreateMap<UpdateTrainerDTO, Trainer>();
            CreateMap<SessionBooking, SessionBookingDTO>().ReverseMap();
            CreateMap<CreateSessionBookingDTO, SessionBooking>();
            CreateMap<UpdateSessionBookingDTO, SessionBooking>();
        }
    }
}
