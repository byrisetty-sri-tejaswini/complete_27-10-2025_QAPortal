using AutoMapper;
using QAPortal_Backend.Shared.DTOs;
using QAPortal_Backend.DataAccessLayer.Entities;
using System.Runtime.InteropServices;

namespace QAPortal_Backend.BusinessLogicLayer.Profiles
{
    public class QuestionProfile : Profile
    {
        public QuestionProfile()
        {
            // Question to QuestionDTO mapping
            CreateMap<Question, QuestionDTO>()
                .ForMember(dest => dest.Answers, opt => opt.MapFrom(src => src.Answers))
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User != null ? src.User.Username : "Deleted User"))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.RejectionComment, opt => opt.MapFrom(src => src.RejectionComment));

            // QuestionCreateDTO to Question mapping
            CreateMap<QuestionCreateDTO, Question>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Answers, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore())
                .ForMember(dest => dest.IsEnded, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "pending"))
                .ForMember(dest => dest.RejectionComment, opt => opt.MapFrom(src => (string?)null)); 
        }
    }
}