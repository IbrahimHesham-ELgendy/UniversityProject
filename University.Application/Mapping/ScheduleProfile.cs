using AutoMapper;
using University.Application.DTOs.Schedule;
using University.Core.Entities;

namespace University.Application.Mapping;

public class ScheduleProfile : Profile
{
    public ScheduleProfile()
    {
        CreateMap<Schedule, ScheduleDto>()
            .ForMember(dest => dest.CourseCode,
                opt => opt.MapFrom(src => src.Course.Code))
            .ForMember(dest => dest.CourseTitle,
                opt => opt.MapFrom(src => src.Course.Title))
            .ForMember(dest => dest.ProfessorName,
                opt => opt.MapFrom(src =>
                    $"{src.Professor.ApplicationUser.FirstName} " +
                    $"{src.Professor.ApplicationUser.LastName}"))
            .ForMember(dest => dest.ClassroomFullName,
                opt => opt.MapFrom(src =>
                    $"{src.Classroom.Building} - " +
                    $"Floor {src.Classroom.Floor} - " +
                    $"Room {src.Classroom.RoomNumber}"))
            .ForMember(dest => dest.ClassroomCapacity,
                opt => opt.MapFrom(src => src.Classroom.Capacity))
            .ForMember(dest => dest.SemesterName,
                opt => opt.MapFrom(src => src.Course.Semester.Name));
    }
}
