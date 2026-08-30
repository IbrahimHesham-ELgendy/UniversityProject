using AutoMapper;
using University.Application.DTOs.Course;
using University.Application.Features.Courses.Commands.CreateCourse;
using University.Application.Features.Courses.Commands.UpdateCourse;
using University.Core.Entities;
using University.Core.Enums;

namespace University.Application.Mapping
{
    public class CourseProfile : Profile
    {
        public CourseProfile()
        {
            CreateMap<Course, CourseDto>()
                .ForMember(dest => dest.DepartmentName,
                    opt => opt.MapFrom(src => src.Department.Name))
                .ForMember(dest => dest.SemesterName,
                    opt => opt.MapFrom(src => src.Semester.Name))
                .ForMember(dest => dest.EnrolledCount,
                    opt => opt.MapFrom(src =>
                        src.Enrollments.Count(e => e.Status == EnrollmentStatus.Active)))
                .ForMember(dest => dest.AvailableSeats,
                    opt => opt.MapFrom(src =>
                        src.Capacity - src.Enrollments.Count(e => e.Status == EnrollmentStatus.Active)))
                .ForMember(dest => dest.IsFull,
                    opt => opt.MapFrom(src =>
                        src.Enrollments.Count(e => e.Status == EnrollmentStatus.Active) >= src.Capacity))
                .ForMember(dest => dest.Prerequisites,
                    opt => opt.MapFrom(src =>
                        src.Prerequisites.Select(p => p.PrerequisiteCourse)));

            CreateMap<Course, CourseDetailsDto>()
                .IncludeBase<Course, CourseDto>()
                .ForMember(dest => dest.EnrolledStudents,
                    opt => opt.MapFrom(src =>
                        src.Enrollments
                            .Where(e => e.Status == EnrollmentStatus.Active)
                            .Select(e => e.Student)));

            CreateMap<Course, CourseSummaryDto>();

            CreateMap<CreateCourseCommand, Course>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.Department, opt => opt.Ignore())
                .ForMember(dest => dest.Semester, opt => opt.Ignore())
                .ForMember(dest => dest.Enrollments, opt => opt.Ignore())
                .ForMember(dest => dest.Schedules, opt => opt.Ignore())
                .ForMember(dest => dest.Prerequisites, opt => opt.Ignore())
                .ForMember(dest => dest.RequiredFor, opt => opt.Ignore());



            CreateMap<UpdateCourseCommand, Course>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.Department, opt => opt.Ignore())
                .ForMember(dest => dest.Semester, opt => opt.Ignore())
                .ForMember(dest => dest.Enrollments, opt => opt.Ignore())
                .ForMember(dest => dest.Schedules, opt => opt.Ignore())
                .ForMember(dest => dest.Prerequisites, opt => opt.Ignore())
                .ForMember(dest => dest.RequiredFor, opt => opt.Ignore());

        }
    }
}
