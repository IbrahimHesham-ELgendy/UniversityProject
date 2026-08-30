using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using University.Core.Common;

namespace University.Core.Entities
{
    public class Schedule : BaseEntity
    {
        [Required]
        public DayOfWeek Day { get; set; }

        [Required]
        public TimeOnly StartTime { get; set; }

        [Required]
        public TimeOnly EndTime { get; set; }

        [Required]
        [ForeignKey(nameof(Course))]
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(Professor))]
        public int ProfessorId { get; set; }
        public Professor Professor { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(Classroom))]
        public int ClassroomId { get; set; }
        public Classroom Classroom { get; set; } = null!;
    }
}
