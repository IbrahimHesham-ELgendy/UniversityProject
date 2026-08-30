using University.Core.Entities;

namespace University.Core.Interfaces
{
    public interface IFacultyRepository : IRepository<Faculty>
    {
        Task<Faculty?> GetByIdWithDepartmentsAsync(int facultyId, CancellationToken cancellationToken = default);
        Task<bool> HasDepartmentsAsync(int facultyId, CancellationToken cancellationToken = default);
        Task<bool> NameExistsAsync(string name, int? excludeFacultyId = null, CancellationToken cancellationToken = default);
    }
}
