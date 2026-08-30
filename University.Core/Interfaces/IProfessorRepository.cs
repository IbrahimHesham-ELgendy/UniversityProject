using University.Core.Entities;
using University.Core.Enums;

namespace University.Core.Interfaces
{
    public interface IProfessorRepository : IRepository<Professor>
    {
        Task<Professor?> GetByIdWithDetailsAsync(int professorId, CancellationToken cancellationToken = default);
        Task<Professor?> GetByApplicationUserIdAsync(string applicationUserId, CancellationToken cancellationToken = default);
        Task<int> GetCourseCountForSemesterAsync(int professorId, int semesterId, CancellationToken cancellationToken = default);
        Task<bool> HasScheduleConflictAsync(int professorId, DayOfWeek day, TimeOnly startTime, TimeOnly endTime, int? excludeScheduleId = null, CancellationToken cancellationToken = default);
        Task<bool> HasFutureSchedulesAsync(int professorId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Professor>> GetFilteredAsync(int? departmentId, ProfessorRank? rank, bool? isActive, int pageIndex, int pageSize, CancellationToken cancellationToken = default);
    }
}
