using AutoMapper;
using University.Application.DTOs.Course;
using University.Application.DTOs.Department;
using University.Application.DTOs.Professor;
using University.Application.DTOs.Student;
using University.Application.Features.Departments.Commands.CreateDepartment;
using University.Application.Features.Departments.Commands.UpdateDepartment;
using University.Core.Entities;

namespace University.Application.Mapping
{
    public class DepartmentProfile : Profile
    {
        public DepartmentProfile()
        {
            CreateMap<Department, DepartmentDto>()
                .ForMember(dest => dest.FacultyName,
                           opt => opt.MapFrom(src => src.Faculty.Name))
                .ForMember(dest => dest.StudentsCount,
                           opt => opt.MapFrom(scr => scr.Students.Count()))
                .ForMember(dest => dest.ProfessorsCount,
                           opt => opt.MapFrom(scr => scr.Professors.Count()))
                .ForMember(dest => dest.CoursesCount,
                           opt => opt.MapFrom(scr => scr.Courses.Count()));

            CreateMap<Department, DepartmentDetailsDto>()
                .IncludeBase<Department, DepartmentDto>();

            CreateMap<Student, StudentSummaryDto>()
                .ForMember(dest => dest.FullName,
                                          opt => opt.MapFrom(src => $"{src.ApplicationUser.FirstName} {src.ApplicationUser.LastName}"));

            CreateMap<Professor, ProfessorSummaryDto>()
                .ForMember(dest => dest.FullName,
                                          opt => opt.MapFrom(src => $"{src.ApplicationUser.FirstName} {src.ApplicationUser.LastName}"));

            CreateMap<Course, CourseSummaryDto>();

            CreateMap<CreateDepartmentCommand, Department>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.Faculty, opt => opt.Ignore())
                .ForMember(dest => dest.Students, opt => opt.Ignore())
                .ForMember(dest => dest.Professors, opt => opt.Ignore())
                .ForMember(dest => dest.Courses, opt => opt.Ignore());

            CreateMap<UpdateDepartmentCommand, Department>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.Faculty, opt => opt.Ignore())
                .ForMember(dest => dest.Students, opt => opt.Ignore())
                .ForMember(dest => dest.Professors, opt => opt.Ignore())
                .ForMember(dest => dest.Courses, opt => opt.Ignore());
        }
    }
}
