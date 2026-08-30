using University.Core.Enums;

namespace University.Application.DTOs.Semester
{
    public class SemesterSummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = string.Empty;
        public SemesterType Type { get; set; }
        public bool IsActive { get; set; }
    }
}
