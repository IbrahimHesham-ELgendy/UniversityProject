using University.Application.DTOs.Course;
using University.Application.DTOs.Professor;
using University.Application.DTOs.Student;

namespace University.Application.DTOs.Department
{
    public class DepartmentDetailsDto : DepartmentDto
    {
        public ICollection<StudentSummaryDto> Students { get; set; } = new List<StudentSummaryDto>();
        public ICollection<ProfessorSummaryDto> Professors { get; set; } = new List<ProfessorSummaryDto>();
        public ICollection<CourseSummaryDto> Courses { get; set; } = new List<CourseSummaryDto>();
    }
}
