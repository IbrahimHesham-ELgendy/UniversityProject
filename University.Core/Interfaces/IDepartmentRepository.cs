using University.Core.Entities;

namespace University.Core.Interfaces
{
    public interface IDepartmentRepository : IRepository<Department>
    {
        Task<Department?> GetByIdWithDetailsAsync(int departmentId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Department>> GetByFacultyIdPagedAsync(int facultyId, int pageIndex, int pageSize, CancellationToken cancellationToken = default);
        Task<bool> HasStudentsAsync(int departmentId, CancellationToken cancellationToken = default);
        Task<bool> HasProfessorsAsync(int departmentId, CancellationToken cancellationToken = default);
        Task<bool> HasCoursesAsync(int departmentId, CancellationToken cancellationToken = default);
        Task<bool> NameExistsInFacultyAsync(string name, int facultyId, int? excludeDepartmentId = null, CancellationToken cancellationToken = default);
    }
}
