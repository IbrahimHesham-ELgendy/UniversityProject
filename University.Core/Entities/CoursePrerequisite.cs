using System.ComponentModel.DataAnnotations.Schema;

namespace University.Core.Entities
{
    public class CoursePrerequisite
    {
        [ForeignKey(nameof(Course))]
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;

        [ForeignKey(nameof(PrerequisiteCourse))]
        public int PrerequisiteCourseId { get; set; }
        public Course PrerequisiteCourse { get; set; } = null!;
    }
}
