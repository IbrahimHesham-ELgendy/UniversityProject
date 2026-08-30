using System.ComponentModel.DataAnnotations;
using University.Core.Common;

namespace University.Core.Entities
{
    public class Classroom : BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string Building { get; set; } = string.Empty;

        [Required]
        [Range(0, 20, ErrorMessage = "Floor must be between 0 and 20")]
        public int Floor { get; set; }

        [Required]
        [MaxLength(10)]
        public string RoomNumber { get; set; } = string.Empty;

        [Required]
        [Range(10, 500, ErrorMessage = "Capacity must be between 10 and 500")]
        public int Capacity { get; set; }

        // Navigation Properties
        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    }
}
