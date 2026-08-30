using University.Application.DTOs.Schedule;
using University.Application.DTOs.Student;

namespace University.Application.DTOs.Course
{
    public class CourseDetailsDto : CourseDto
    {
        public ICollection<ScheduleSummaryDto> Schedules { get; set; } = new List<ScheduleSummaryDto>();
        public ICollection<StudentSummaryDto> EnrolledStudents { get; set; } = new List<StudentSummaryDto>();
    }
}
