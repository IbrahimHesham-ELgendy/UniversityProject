using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using University.Core.Common;
using University.Core.Enums;
using University.Core.Identity;

namespace University.Core.Entities
{
    public class Student : BaseEntity
    {
        [Required]
        [MaxLength(14)]
        [MinLength(14)]
        public string NationalId { get; set; } = string.Empty;

        [Required]
        public StudentLevel Level { get; set; } = StudentLevel.First;

        [Required]
        public StudentStatus Status { get; set; } = StudentStatus.Active;

        [Required]
        [Column(TypeName = "decimal(3,2)")]
        [Range(0.0, 4.0, ErrorMessage = "GPA must be between 0.0 and 4.0")]
        public decimal GPA { get; set; } = 0.0m;

        [Required]
        public DateTime EnrollmentDate { get; set; }

        [Required]
        [ForeignKey(nameof(ApplicationUser))]
        public string ApplicationUserId { get; set; } = string.Empty;
        public ApplicationUser ApplicationUser { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(Department))]
        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
