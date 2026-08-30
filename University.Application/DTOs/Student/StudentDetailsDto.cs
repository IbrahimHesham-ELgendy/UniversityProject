using University.Application.DTOs.Enrollment;

namespace University.Application.DTOs.Student
{
    public class StudentDetailsDto : StudentDto
    {
        public ICollection<EnrollmentSummaryDto> CurrentEnrollments { get; set; } = new List<EnrollmentSummaryDto>();
        public ICollection<EnrollmentSummaryDto> EnrollmentHistory { get; set; } = new List<EnrollmentSummaryDto>();
        public int TotalCreditHoursCompleted { get; set; }
        public int CurrentSemesterCreditHours { get; set; }
    }
}
