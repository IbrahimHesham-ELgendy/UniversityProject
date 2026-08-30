using University.Application.DTOs.Schedule;

namespace University.Application.DTOs.Enrollment
{
    public class EnrollmentDetailsDto : EnrollmentDto
    {
        public string DepartmentName { get; set; } = string.Empty;
        public ICollection<ScheduleSummaryDto> CourseSchedules { get; set; } = new List<ScheduleSummaryDto>();
    }
}
