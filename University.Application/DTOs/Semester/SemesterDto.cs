using University.Core.Enums;

namespace University.Application.DTOs.Semester
{
    public class SemesterDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = string.Empty;
        public SemesterType Type { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime RegistrationStartDate { get; set; }
        public DateTime RegistrationEndDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsRegistrationOpen { get; set; }
        public int CoursesCount { get; set; }
        public int EnrollmentsCount { get; set; }
    }
}
