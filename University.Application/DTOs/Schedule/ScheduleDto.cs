namespace University.Application.DTOs.Schedule
{
    public class ScheduleDto
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public int ProfessorId { get; set; }
        public string ProfessorName { get; set; } = string.Empty;
        public int ClassroomId { get; set; }
        public string ClassroomFullName { get; set; } = string.Empty;
        public int ClassroomCapacity { get; set; }
        public DayOfWeek Day { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string SemesterName { get; set; } = string.Empty;
    }
}
