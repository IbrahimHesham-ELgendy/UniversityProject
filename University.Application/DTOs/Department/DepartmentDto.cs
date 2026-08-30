namespace University.Application.DTOs.Department
{
    public class DepartmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int FacultyId { get; set; }
        public string FacultyName { get; set; } = string.Empty;
        public int StudentsCount { get; set; }
        public int ProfessorsCount { get; set; }
        public int CoursesCount { get; set; }
    }
}
