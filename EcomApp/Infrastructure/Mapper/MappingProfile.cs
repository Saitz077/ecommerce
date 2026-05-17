using AutoMapper;
using Entities.DTOs;
using Entities.Models;

namespace EcomApp.Infrastructure.Mapper{

    public class MappingProfile : Profile
{
    public MappingProfile()
    {
            CreateMap<UserDTO, User>();
            CreateMap<UserDtoForCreation, User>();
            CreateMap<UserDtoForUpdate, User>();
            CreateMap<RegisterDTO, User>();
            CreateMap<ResetPasswordDto, User>();
    }
}

}