using University.Core.Enums;

namespace University.Application.DTOs.Professor
{
    public class ProfessorSummaryDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public ProfessorRank Rank { get; set; }
    }
}
