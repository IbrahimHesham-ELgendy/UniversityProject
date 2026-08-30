using System.ComponentModel.DataAnnotations;
using University.Core.Common;
using University.Core.Enums;

namespace University.Core.Entities
{
    public class Semester : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(9)]
        public string AcademicYear { get; set; } = string.Empty;

        [Required]
        public SemesterType Type { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public DateTime RegistrationStartDate { get; set; }

        [Required]
        public DateTime RegistrationEndDate { get; set; }

        [Required]
        public bool IsActive { get; set; } = false;

        // Navigation Properties
        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
