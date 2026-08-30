using University.Application.DTOs.Schedule;

namespace University.Application.DTOs.Classroom
{
    public class ClassroomScheduleDto : ClassroomDto
    {
        public ICollection<ScheduleSummaryDto> Schedules { get; set; } = new List<ScheduleSummaryDto>();
    }
}
