using University.Core.Entities;
using University.Core.Enums;

namespace University.Core.Interfaces
{
    public interface IStudentRepository : IRepository<Student>
    {
        Task<Student?> GetByIdWithDetailsAsync(int studentId, CancellationToken cancellationToken = default);
        Task<Student?> GetByApplicationUserIdAsync(string applicationUserId, CancellationToken cancellationToken = default);
        Task<Student?> GetByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default);
        Task<bool> HasActiveEnrollmentsAsync(int studentId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Student>> GetByDepartmentIdAsync(int departmentId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Student>> GetFilteredAsync(int? departmentId, StudentLevel? level, StudentStatus? status, int pageIndex, int pageSize, CancellationToken cancellationToken = default);
    }
}
