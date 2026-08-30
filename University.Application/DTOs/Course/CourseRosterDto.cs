using University.Application.DTOs.Enrollment;

namespace University.Application.DTOs.Course
{
    public class CourseRosterDto
    {
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public int EnrolledCount { get; set; }
        public int AvailableSeats { get; set; }
        public ICollection<EnrollmentDto> Enrollments { get; set; } = new List<EnrollmentDto>();
    }
}
