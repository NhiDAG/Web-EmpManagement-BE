using AutoMapper;
using EmployeeManagement.Commands.Request;
using EmployeeManagement.Model.DTO;
using EmployeeManagement.Model.Entity;


namespace EmployeeManagement.Configuration
{
    public class MappingConfiguration : Profile
    {
        public MappingConfiguration()
        {
            CreateMap<Employee, EmployeeDTO>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ReverseMap();

            CreateMap<Employee, CreateEmployeeCommand>()
                .ReverseMap();

            CreateMap<ChatMessage, ChatMessageDTO>()
                .ReverseMap();

            CreateMap<ChatMessage, SendMessageCommand>()
                .ReverseMap();

        }
    }
}
