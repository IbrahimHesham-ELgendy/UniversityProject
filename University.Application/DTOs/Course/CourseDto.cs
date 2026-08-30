namespace University.Application.DTOs.Course
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int CreditHours { get; set; }
        public int Capacity { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public int EnrolledCount { get; set; }
        public int AvailableSeats { get; set; }
        public bool IsFull { get; set; }
        public ICollection<CourseSummaryDto> Prerequisites { get; set; } = new List<CourseSummaryDto>();
    }
}
