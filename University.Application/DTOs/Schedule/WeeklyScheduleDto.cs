namespace University.Application.DTOs.Schedule
{
    public class WeeklyScheduleDto
    {
        public DayOfWeek Day { get; set; }
        public ICollection<ScheduleDto> Slots { get; set; } = new List<ScheduleDto>();
    }
}
