using AutoMapper;
using Application.DTOs.User;
using Domain.Entities.Users;


namespace Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {

        CreateMap<User, UserDto>();
        CreateMap<User, UserListDto>();

    }
}