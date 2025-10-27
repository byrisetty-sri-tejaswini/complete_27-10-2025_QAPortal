// In your AutoMapper profile (e.g., MappingProfile.cs)
using AutoMapper;
using QAPortal_Backend.DataAccessLayer.Entities;
using QAPortal_Backend.Shared.DTOs;

namespace QAPortal_Backend.Shared.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ... existing mappings ...

            // Vote mappings
            CreateMap<Vote, VoteDTO>();
            CreateMap<VoteCreateDTO, Vote>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // Update Answer mapping to include Votes
            CreateMap<Answer, AnswerDTO>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.Username))
                .ForMember(dest => dest.UserVote, opt => opt.Ignore()); // Will be set manually in service

            // If you need reverse mapping for updates
            CreateMap<VoteDTO, Vote>();
        }
    }
}