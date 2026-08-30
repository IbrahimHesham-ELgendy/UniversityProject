using AutoMapper;
using University.Application.DTOs.Professor;
using University.Core.Entities;

namespace University.Application.Mapping
{
    public class ProfessorProfile : Profile
    {
        public ProfessorProfile()
        {
            CreateMap<Professor, ProfessorDto>()
                .ForMember(dest => dest.FullName,
                    opt => opt.MapFrom(src =>
                        $"{src.ApplicationUser.FirstName} {src.ApplicationUser.LastName}"))
                .ForMember(dest => dest.Email,
                    opt => opt.MapFrom(src => src.ApplicationUser.Email))
                .ForMember(dest => dest.PhoneNumber,
                    opt => opt.MapFrom(src => src.ApplicationUser.PhoneNumber))
                .ForMember(dest => dest.DepartmentName,
                    opt => opt.MapFrom(src => src.Department.Name));

            CreateMap<Professor, ProfessorDetailsDto>()
                .IncludeBase<Professor, ProfessorDto>()
                .ForMember(dest => dest.CurrentSemesterCoursesCount,
                    opt => opt.MapFrom(src =>
                        src.Schedules
                            .Select(s => s.CourseId)
                            .Distinct()
                            .Count()));
        }
    }
}
