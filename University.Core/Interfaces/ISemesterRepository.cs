using University.Core.Entities;
using University.Core.Enums;

namespace University.Core.Interfaces
{
    public interface ISemesterRepository : IRepository<Semester>
    {
        Task<Semester?> GetActiveSemesterAsync(CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Semester>> GetFilteredAsync(bool? isActive, SemesterType? type, int pageIndex, int pageSize, CancellationToken cancellationToken = default);
        Task<bool> HasOpenSemesterAsync(CancellationToken cancellationToken = default);
        Task<bool> HasCoursesAsync(int semesterId, CancellationToken cancellationToken = default);
        Task<bool> HasEnrollmentsAsync(int semesterId, CancellationToken cancellationToken = default);
        Task<bool> IsRegistrationOpenAsync(int semesterId, CancellationToken cancellationToken = default);
    }
}
