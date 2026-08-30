using Microsoft.EntityFrameworkCore;
using University.Core.Entities;
using University.Core.Interfaces;
using University.Infrastructure.Data;

namespace University.Infrastructure.Repositories
{
    public class FacultyRepository : Repository<Faculty>, IFacultyRepository
    {
        public FacultyRepository(AppDbContext context) : base(context) { }

        public async Task<Faculty?> GetByIdWithDepartmentsAsync(int facultyId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Include(f => f.Departments)
                .FirstOrDefaultAsync(f => f.Id == facultyId, cancellationToken);

        public async Task<bool> HasDepartmentsAsync(int facultyId, CancellationToken cancellationToken = default)
            => await _context.Departments.AnyAsync(d => d.FacultyId == facultyId, cancellationToken);

        public async Task<bool> NameExistsAsync(string name, int? excludeFacultyId = null, CancellationToken cancellationToken = default)
            => await _dbSet.AnyAsync(f => f.Name == name
                && (excludeFacultyId == null || f.Id != excludeFacultyId), cancellationToken);
    }
}
