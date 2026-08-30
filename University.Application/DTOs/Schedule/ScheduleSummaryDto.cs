namespace University.Application.DTOs.Schedule
{
    public class ScheduleSummaryDto
    {
        public int Id { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
        public string ProfessorName { get; set; } = string.Empty;
        public DayOfWeek Day { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
    }
}
