using University.Application.DTOs.Department;

namespace University.Application.DTOs.Faculty
{
    public class FacultyDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Dean { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int DepartmentsCount { get; set; }
        public ICollection<DepartmentSummaryDto> Departments { get; set; } = new List<DepartmentSummaryDto>();
    }
}
