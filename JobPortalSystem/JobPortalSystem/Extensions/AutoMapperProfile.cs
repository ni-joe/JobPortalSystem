using AutoMapper;
using JobPortalSystem.Domain.Models;
using JobPortalSystem.Domain.Services.SignUp.DTOs;
using JobPortalSystem.Domain.Services.Profile.DTOs;
using JobPortalSystem.Domain.Services.JobPortal.Dto;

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
             CreateMap<QualificationDto, Qualification>();

            CreateMap<WorkExperienceDto, WorkExperience>();
            CreateMap<Skill, SkillDto>();
            CreateMap<ResumeDto, Resume>();

            CreateMap<Qualification, QualificationDto>();

            CreateMap<WorkExperience, WorkExperienceDto>();

            CreateMap<Resume, ResumeDto>();

           // CreateMap<JobSeekerProfile, JobSeekerProfileDto>()
           //.ForMember(dest => dest.Skills,
           //    opt => opt.MapFrom(src =>
           //        src.JobSeekerProfileSkills.Select(x => x.Skill)));
            CreateMap<JobPost, JobDetailsDto>()
            .ForMember(d => d.LocationName,
                o => o.MapFrom(s => s.Location.Name))
            .ForMember(d => d.CompanyName,
                o => o.MapFrom(s => s.Company.LegalName))
            .ForMember(d => d.CategoryName,
                o => o.MapFrom(s => s.JobCategory.Name))
            .ForMember(d => d.IndustryName,
         
            o => o.MapFrom(s => s.Industry.Name));

            //        CreateMap<JobSeekerProfile, JobSeekerProfileDto>()
            //.ForMember(dest => dest.UserName,
            //    opt => opt.MapFrom(src =>
            //        src.JobSeeker.SystemUser.AuthUser.UserName))

            //.ForMember(dest => dest.FirstName,
            //    opt => opt.MapFrom(src =>
            //        src.JobSeeker.SystemUser.FirstName))

            //.ForMember(dest => dest.LastName,
            //    opt => opt.MapFrom(src =>
            //        src.JobSeeker.SystemUser.LastName))

            //.ForMember(dest => dest.Phone,
            //    opt => opt.MapFrom(src =>
            //        src.JobSeeker.SystemUser.Phone))

            //.ForMember(dest => dest.Email,
            //    opt => opt.MapFrom(src =>
            //        src.JobSeeker.SystemUser.Email))

            //.ForMember(dest => dest.Role,
            //    opt => opt.MapFrom(src =>
            //        (int)src.JobSeeker.SystemUser.Role))

            //.ForMember(dest => dest.Skills,
            //    opt => opt.MapFrom(src => src.JobSeekerProfileSkills));
            CreateMap<JobSeekerProfile, JobSeekerProfileDto>()

            .ForMember(dest => dest.UserName,
                opt => opt.MapFrom(src =>
                    src.JobSeeker.SystemUser.AuthUser.UserName))

            .ForMember(dest => dest.FirstName,
                opt => opt.MapFrom(src =>
                    src.JobSeeker.SystemUser.FirstName))

            .ForMember(dest => dest.LastName,
                opt => opt.MapFrom(src =>
                    src.JobSeeker.SystemUser.LastName))

            .ForMember(dest => dest.Phone,
                opt => opt.MapFrom(src =>
                    src.JobSeeker.SystemUser.Phone))

            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src =>
                    src.JobSeeker.SystemUser.Email))

            .ForMember(dest => dest.Role,
                opt => opt.MapFrom(src =>
                    src.JobSeeker.SystemUser.Role.ToString()))

            .ForMember(dest => dest.Skills,
                opt => opt.MapFrom(src =>
                    src.JobSeekerProfileSkills));

            CreateMap<JobSeekerProfileSkill, SkillDto>()
                .ForMember(dest => dest.SkillId,
                    opt => opt.MapFrom(src => src.SkillId))
                .ForMember(dest => dest.Name,
                    opt => opt.MapFrom(src => src.Skill.Name))
                .ForMember(dest => dest.Description,
                    opt => opt.MapFrom(src => src.Skill.Description));
            CreateMap<Skill, SkillDto>()
    .ForMember(dest => dest.SkillId,
        opt => opt.MapFrom(src => src.Id));

            CreateMap<SavedJob, SavedJobDto>()
           .ForMember(d => d.JobPostId,
               o => o.MapFrom(s => s.Job))
           .ForMember(d => d.JobTitle,
               o => o.MapFrom(s => s.JobPost.JobTitle))
           .ForMember(d => d.CompanyName,
               o => o.MapFrom(s => s.JobPost.Company.LegalName))
           .ForMember(d => d.LocationName,
               o => o.MapFrom(s => s.JobPost.Location.Name));

            CreateMap<JobApplication, JobApplicationDto>()
         .ForMember(d => d.JobTitle,
             o => o.MapFrom(s => s.JobPost.JobTitle))
         .ForMember(d => d.ResumeTitle,
             o => o.MapFrom(s => s.Resume.Title));


            CreateMap<Interview, InterviewScheduleDto>()
            .ForMember(d => d.JobTitle,
                o => o.MapFrom(s =>
                    s.Job != null ? s.Job.JobTitle : null))
            .ForMember(d => d.CompanyName,
                o => o.MapFrom(s => s.Company.LegalName));

        }
    }
}
