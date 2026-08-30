using University.Core.Entities;

namespace University.Core.Interfaces
{
    public interface ICourseRepository : IRepository<Course>
    {
        Task<Course?> GetByIdWithDetailsAsync(int courseId, CancellationToken cancellationToken = default);
        Task<Course?> GetByCodeAsync(string code, int semesterId, CancellationToken cancellationToken = default);
        Task<bool> CodeExistsInSemesterAsync(string code, int semesterId, int? excludeCourseId = null, CancellationToken cancellationToken = default);
        Task<bool> HasEnrollmentsAsync(int courseId, CancellationToken cancellationToken = default);
        Task<bool> IsPrerequisiteForAnotherCourseAsync(int courseId, CancellationToken cancellationToken = default);
        Task<bool> HasCompletedPrerequisitesAsync(int studentId, int courseId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Course>> GetPrerequisitesAsync(int courseId, CancellationToken cancellationToken = default);
        Task<int> GetEnrolledCountAsync(int courseId, int semesterId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Course>> GetByDepartmentIdAsync(int departmentId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Course>> GetFilteredAsync(int? departmentId, int? semesterId, bool? isFull, int pageIndex, int pageSize, CancellationToken cancellationToken = default);
    }
}
