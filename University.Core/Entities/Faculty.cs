using System.ComponentModel.DataAnnotations;
using University.Core.Common;

namespace University.Core.Entities
{
    public class Faculty : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Dean { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        // Navigation Properties
        public ICollection<Department> Departments { get; set; } = new List<Department>();
    }
}
