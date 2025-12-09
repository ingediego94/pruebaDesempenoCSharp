using AutoMapper;
using projCSharp.Domain;
using projCSharp.Domain.Entities;

namespace projCSharp.Application.DTOs;

public class MapProfile : Profile
{
    public MapProfile()
    {
        // Map Roles
        CreateMap<RoleCreateUpdateDto, Role>();
        
        // Map Users
        CreateMap<UserCreateUpdateDto, User>();
        
        // JWT
        CreateMap<RegisterDto, User>();
        CreateMap<User, RegisterDto>();
        
        CreateMap<User, UserRegisterResponseDto>();
        CreateMap<UserRegisterResponseDto, User>();
        
        CreateMap<UserAuthResponseDto, User>();
        CreateMap<User, UserAuthResponseDto>();
        
    }
}