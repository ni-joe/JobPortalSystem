using AutoMapper;
using JobPortalSystem.Domain.Models;
using JobPortalSystem.Domain.Services.SignUp.DTOs;

namespace JobPortalSystem.Extensions
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<RegisterDto, SystemUser>()
                .ForMember(
                    dest => dest.Email,
                    opt => opt.MapFrom(
                        src => src.Email.Trim().ToLowerInvariant()))
                .ForMember(
                    dest => dest.IsEmailVerified,
                    opt => opt.MapFrom(src => false))
                .ForMember(
                    dest => dest.VerificationTokenHash,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.TokenExpiry,
                    opt => opt.Ignore());

            CreateMap<SystemUser, AuthUser>()
                .ForMember(
                    dest => dest.Id,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.SystemUserId,
                    opt => opt.MapFrom(src => src.Id))
                .ForMember(
                    dest => dest.SystemUser,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.UserName,
                    opt => opt.MapFrom(src => src.Email))
                .ForMember(
                    dest => dest.Password,
                    opt => opt.Ignore());

        }
    }
}
