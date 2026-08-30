using University.Application.DTOs.Schedule;

namespace University.Application.DTOs.Professor
{
    public class ProfessorDetailsDto : ProfessorDto
    {
        public ICollection<ScheduleSummaryDto> Schedules { get; set; } = new List<ScheduleSummaryDto>();
        public int CurrentSemesterCoursesCount { get; set; }
    }
}
