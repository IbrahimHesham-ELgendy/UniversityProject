using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using University.Core.Enums;

namespace University.Core.Entities
{
    public class Enrollment
    {
        [Required]
        [ForeignKey(nameof(Student))]
        public int StudentId { get; set; }

        [Required]
        [ForeignKey(nameof(Course))]
        public int CourseId { get; set; }

        [Required]
        [ForeignKey(nameof(Semester))]
        public int SemesterId { get; set; }

        [Required]
        public DateTime EnrollDate { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(5,2)")]
        [Range(0.0, 100.0, ErrorMessage = "Grade must be between 0 and 100")]
        public decimal? Grade { get; set; }  // Nullable until graded

        [Required]
        public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;

        // Navigation Properties
        public Student Student { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public Semester Semester { get; set; } = null!;
    }
}
