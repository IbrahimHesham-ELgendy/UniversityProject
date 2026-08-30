using AutoMapper;
using University.Application.DTOs.Enrollment;
using University.Application.DTOs.Student;
using University.Core.Entities;
using University.Core.Enums;

namespace University.Application.Mapping;

public class StudentProfile : Profile
{
    public StudentProfile()
    {
        CreateMap<Student, StudentDto>()
            .ForMember(dest => dest.FullName,
                opt => opt.MapFrom(src =>
                    $"{src.ApplicationUser.FirstName} {src.ApplicationUser.LastName}"))
            .ForMember(dest => dest.Email,
                opt => opt.MapFrom(src => src.ApplicationUser.Email))
            .ForMember(dest => dest.PhoneNumber,
                opt => opt.MapFrom(src => src.ApplicationUser.PhoneNumber))
            .ForMember(dest => dest.DepartmentName,
                opt => opt.MapFrom(src => src.Department.Name));

        CreateMap<Student, StudentDetailsDto>()
            .IncludeBase<Student, StudentDto>()
            .ForMember(dest => dest.CurrentEnrollments,
                opt => opt.MapFrom(src =>
                    src.Enrollments.Where(e => e.Status == EnrollmentStatus.Active)))
            .ForMember(dest => dest.EnrollmentHistory,
                opt => opt.MapFrom(src =>
                    src.Enrollments.Where(e => e.Status != EnrollmentStatus.Active)))
            .ForMember(dest => dest.TotalCreditHoursCompleted,
                opt => opt.MapFrom(src =>
                    src.Enrollments
                        .Where(e => e.Status == EnrollmentStatus.Completed)
                        .Sum(e => e.Course.CreditHours)))
            .ForMember(dest => dest.CurrentSemesterCreditHours,
                opt => opt.Ignore());

        CreateMap<Enrollment, EnrollmentSummaryDto>()
            .ForMember(dest => dest.CourseCode,
                opt => opt.MapFrom(src => src.Course.Code))
            .ForMember(dest => dest.CourseTitle,
                opt => opt.MapFrom(src => src.Course.Title))
            .ForMember(dest => dest.CreditHours,
                opt => opt.MapFrom(src => src.Course.CreditHours))
            .ForMember(dest => dest.SemesterName,
                opt => opt.MapFrom(src => src.Semester.Name));
    }
}
