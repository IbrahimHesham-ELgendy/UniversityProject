using University.Core.Enums;

namespace University.Application.DTOs.Enrollment
{
    public class EnrollmentDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentNationalId { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public int CreditHours { get; set; }
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public DateTime EnrollDate { get; set; }
        public decimal? Grade { get; set; }
        public string? LetterGrade { get; set; }
        public EnrollmentStatus Status { get; set; }
    }
}
