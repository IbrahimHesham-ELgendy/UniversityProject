using University.Core.Enums;

namespace University.Application.DTOs.Enrollment
{
    public class EnrollmentSummaryDto
    {
        public string CourseCode { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public int CreditHours { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public decimal? Grade { get; set; }
        public EnrollmentStatus Status { get; set; }
        public DateTime EnrollDate { get; set; }
    }
}
