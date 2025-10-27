using AutoMapper;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.DataAccessLayer.Entities;

namespace QAPortal_Backend.BusinessLogicLayer.Profiles
{
    public class CommentProfile : Profile
    {
        public CommentProfile()
        {
            // Comment to CommentDTO mapping
            CreateMap<Comment, CommentDTO>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User.Username))
                .ForMember(dest => dest.AnswerId, opt => opt.MapFrom(src => src.AnswerId))
                .ForMember(dest => dest.Replies, opt => opt.Ignore()); // Replies will be handled separately

            // CreateCommentDTO to Comment mapping
            CreateMap<CreateCommentDTO, Comment>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
        }
    }
}