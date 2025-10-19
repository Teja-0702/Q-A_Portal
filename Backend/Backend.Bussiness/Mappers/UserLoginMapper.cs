// Mapping/MapperProfile.cs
using AutoMapper;
using Backend.Data;
using shared;
namespace Backend.Bussiness;
public class Mapper : Profile
{
    public Mapper()
    {
        CreateMap<User, UserLoginDto>();
        CreateMap<User, AuthDto>().ForMember(dest => dest.User, opt => opt.MapFrom(src => src));


        CreateMap<User, AuthDto>()
            .ForMember(dest => dest.User, opt => opt.MapFrom(src => src))
            .ForMember(dest => dest.AccessToken, opt => opt.Ignore());
        CreateMap<Answer, AnswerGetDto>()
           .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
           .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User)); // ← Uses existing User → UserDto map
        CreateMap<User, UserDto>()
        .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
        .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
        .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));
        CreateMap<Question, QuestionGetDto>()
           .ForMember(dest => dest.isOpen, opt => opt.MapFrom(src => src.isOpen));

        CreateMap<QuestionGetDto, Question>().ForMember(dest => dest.isOpen, opt => opt.MapFrom(src => src.isOpen));
        // CreateMap<QuestionGetAnsDto, Question>();
        CreateMap<AnswerGetDto, Answer>();

        CreateMap<Answer,AnswerWithQuestionDto>();

        // CreateMap<Question, QuestionGetAnsDto>()
        // .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
        // .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
        // .ForMember(dest => dest.Answers, opt => opt.MapFrom(src => src.Answers));


        //mapping for question post dto to question entity
        CreateMap<QuestionPostDto, Question>().ReverseMap();

        //mapping for question update dto to question entity
        // CreateMap<QuestionUpdateDto, Question>();

        //mapping for answer dto to answer entity
        CreateMap<AnswerDto, Answer>();
        CreateMap<Question,QuestionUpdateDto>();
            //         .ForMember(dest => dest.QuestionId, opt => opt.Ignore())
        //         .ForMember(dest => dest.UserId, opt => opt.Ignore())
        // .ForMember(dest => dest.Id, opt => opt.Ignore());
        CreateMap<Answer, AnswerPostDto>().ReverseMap();

        //mapping for user signup dto to user entity
        CreateMap<UserSignupDto, User>();
        CreateMap<User,UserDto>().ReverseMap();
    }
}