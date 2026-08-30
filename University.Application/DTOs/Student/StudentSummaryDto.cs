using University.Core.Enums;

namespace University.Application.DTOs.Student
{
    public class StudentSummaryDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public StudentLevel Level { get; set; }
        public StudentStatus Status { get; set; }
    }
}
