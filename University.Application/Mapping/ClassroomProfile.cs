using AutoMapper;
using University.Application.DTOs.Classroom;
using University.Application.DTOs.Schedule;
using University.Application.Features.Classrooms.Commands.CreateClassroom;
using University.Application.Features.Classrooms.Commands.UpdateClassroom;
using University.Core.Entities;

namespace University.Application.Mapping
{
    public class ClassroomProfile : Profile
    {
        public ClassroomProfile()
        {
            CreateMap<Classroom, ClassroomDto>().ForMember(dest => dest.FullRoomName,
                                                           opt => opt.MapFrom(src => $"{src.Building} - Floor {src.Floor} - Room {src.RoomNumber}"));

            CreateMap<Classroom, ClassroomScheduleDto>()
                .IncludeBase<Classroom, ClassroomDto>();

            CreateMap<Schedule, ScheduleSummaryDto>()
                .ForMember(dest => dest.CourseTitle,
                           opt => opt.MapFrom(src => src.Course.Title))
                .ForMember(dest => dest.CourseCode,
                           opt => opt.MapFrom(src => src.Course.Code))
                .ForMember(dest => dest.ProfessorName,
                           opt => opt.MapFrom(src => $"{src.Professor.ApplicationUser.FirstName} " +
                                                     $"{src.Professor.ApplicationUser.LastName}"));

            CreateMap<CreateClassroomCommand, Classroom>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.Schedules, opt => opt.Ignore());

            CreateMap<UpdateClassroomCommand, Classroom>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.Schedules, opt => opt.Ignore());
        }
    }
}
