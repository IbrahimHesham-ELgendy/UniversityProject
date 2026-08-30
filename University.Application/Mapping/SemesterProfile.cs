using AutoMapper;
using University.Application.DTOs.Semester;
using University.Application.Features.Semesters.Commands.CreateSemester;
using University.Application.Features.Semesters.Commands.UpdateSemester;
using University.Core.Entities;

namespace University.Application.Mapping
{
    public class SemesterProfile : Profile
    {
        public SemesterProfile()
        {
            CreateMap<Semester, SemesterDto>()
                .ForMember(dest => dest.IsRegistrationOpen,
                           opt => opt.MapFrom(src => DateTime.UtcNow >= src.RegistrationStartDate &&
                                                     DateTime.UtcNow <= src.RegistrationEndDate))
                .ForMember(dest => dest.CoursesCount,
                           opt => opt.MapFrom(src => src.Courses.Count))
                .ForMember(dest => dest.EnrollmentsCount,
                           opt => opt.MapFrom(src => src.Enrollments.Count));

            CreateMap<Semester, SemesterSummaryDto>();

            CreateMap<CreateSemesterCommand, Semester>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.Courses, opt => opt.Ignore())
                .ForMember(dest => dest.Enrollments, opt => opt.Ignore());

            CreateMap<UpdateSemesterCommand, Semester>()
                .ForMember(dest => dest.IsActive, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.Courses, opt => opt.Ignore())
                .ForMember(dest => dest.Enrollments, opt => opt.Ignore());
        }
    }
}
