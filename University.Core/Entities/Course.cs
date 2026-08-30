using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using University.Core.Common;

namespace University.Core.Entities
{
    public class Course : BaseEntity
    {
        [Required]
        [MaxLength(10)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Range(1, 6, ErrorMessage = "Credit hours must be between 1 and 6")]
        public int CreditHours { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(5, 500)]
        public int Capacity { get; set; }

        [Required]
        [ForeignKey(nameof(Department))]
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(Semester))]
        public int SemesterId { get; set; }
        public Semester Semester { get; set; } = null!;
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
        public ICollection<CoursePrerequisite> Prerequisites { get; set; } = new List<CoursePrerequisite>();
        public ICollection<CoursePrerequisite> RequiredFor { get; set; } = new List<CoursePrerequisite>();
    }
}
