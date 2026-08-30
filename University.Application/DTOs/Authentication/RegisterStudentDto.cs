using University.Core.Enums;

namespace University.Application.DTOs.Authentication
{
    public class RegisterStudentDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string? Address { get; set; }
        public StudentLevel Level { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public int DepartmentId { get; set; }
    }
}
