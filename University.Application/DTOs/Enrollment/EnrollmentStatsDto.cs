namespace University.Application.DTOs.Enrollment
{
    public class EnrollmentStatsDto
    {
        public int SemesterId { get; set; }
        public string SemesterName { get; set; } = string.Empty;
        public int TotalEnrollments { get; set; }
        public int ActiveEnrollments { get; set; }
        public int DroppedEnrollments { get; set; }
        public int CompletedEnrollments { get; set; }
        public int FailedEnrollments { get; set; }
        public double AverageGrade { get; set; }
        public int FullCourses { get; set; }
        public int CoursesWithAvailableSeats { get; set; }
    }
}
