using AutoMapper;
using University.Application.DTOs.Department;
using University.Application.DTOs.Faculty;
using University.Application.Features.Faculties.Commands.CreateFaculty;
using University.Application.Features.Faculties.Commands.UpdateFaculty;
using University.Core.Entities;

namespace University.Application.Mapping
{
    public class FacultyProfile : Profile
    {
        public FacultyProfile()
        {
            CreateMap<Faculty, FacultyDto>()
                .ForMember(des => des.DepartmentsCount,
                           opt => opt.MapFrom(scr => scr.Departments.Count()));

            CreateMap<Department, DepartmentSummaryDto>();

            CreateMap<CreateFacultyCommand, Faculty>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.Departments, opt => opt.Ignore());

            CreateMap<UpdateFacultyCommand, Faculty>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.Departments, opt => opt.Ignore());
        }
    }
}
