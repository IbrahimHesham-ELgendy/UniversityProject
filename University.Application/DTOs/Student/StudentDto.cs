using University.Core.Enums;

namespace University.Application.DTOs.Student
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public StudentLevel Level { get; set; }
        public StudentStatus Status { get; set; }
        public decimal GPA { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
    }
}
