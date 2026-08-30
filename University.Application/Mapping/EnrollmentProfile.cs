using AutoMapper;
using University.Application.DTOs.Enrollment;
using University.Core.Entities;

namespace University.Application.Mapping;

public class EnrollmentProfile : Profile
{
    public EnrollmentProfile()
    {
        CreateMap<Enrollment, EnrollmentDto>()
            .ForMember(dest => dest.StudentName,
                opt => opt.MapFrom(src =>
                    $"{src.Student.ApplicationUser.FirstName} " +
                    $"{src.Student.ApplicationUser.LastName}"))
            .ForMember(dest => dest.StudentNationalId,
                opt => opt.MapFrom(src => src.Student.NationalId))
            .ForMember(dest => dest.CourseCode,
                opt => opt.MapFrom(src => src.Course.Code))
            .ForMember(dest => dest.CourseTitle,
                opt => opt.MapFrom(src => src.Course.Title))
            .ForMember(dest => dest.CreditHours,
                opt => opt.MapFrom(src => src.Course.CreditHours))
            .ForMember(dest => dest.SemesterName,
                opt => opt.MapFrom(src => src.Semester.Name))
            .ForMember(dest => dest.LetterGrade,
                opt => opt.MapFrom(src => ConvertToLetterGrade(src.Grade)));

        CreateMap<Enrollment, EnrollmentDetailsDto>()
            .IncludeBase<Enrollment, EnrollmentDto>()
            .ForMember(dest => dest.DepartmentName,
                opt => opt.MapFrom(src => src.Course.Department.Name))
            .ForMember(dest => dest.CourseSchedules,
                opt => opt.MapFrom(src => src.Course.Schedules));
    }

    private static string? ConvertToLetterGrade(decimal? grade)
        => grade switch
        {
            null => null,
            >= 90 => "A",
            >= 85 => "B+",
            >= 80 => "B",
            >= 75 => "C+",
            >= 70 => "C",
            >= 65 => "D+",
            >= 60 => "D",
            _ => "F"
        };
}
