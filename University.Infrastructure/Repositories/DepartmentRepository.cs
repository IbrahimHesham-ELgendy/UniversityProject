using Microsoft.EntityFrameworkCore;
using University.Core.Entities;
using University.Core.Interfaces;
using University.Infrastructure.Data;

namespace University.Infrastructure.Repositories
{
    public class DepartmentRepository : Repository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(AppDbContext context) : base(context) { }
        public async Task<Department?> GetByIdWithDetailsAsync(int departmentId, CancellationToken cancellationToken = default)
            => await _dbSet
            .Include(d => d.Faculty)
            .FirstOrDefaultAsync(d => d.Id == departmentId, cancellationToken);

        public async Task<IReadOnlyList<Department>> GetByFacultyIdPagedAsync(int facultyId, int pageIndex, int pageSize, CancellationToken cancellationToken = default)
           => await _dbSet
            .Where(d => d.FacultyId == facultyId)
            .Include(d => d.Faculty)
            .AsNoTracking()
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        public async Task<bool> HasStudentsAsync(int departmentId, CancellationToken cancellationToken = default)
            => await _context.Students.AnyAsync(s => s.DepartmentId == departmentId, cancellationToken);

        public async Task<bool> HasProfessorsAsync(int departmentId, CancellationToken cancellationToken = default)
            => await _context.Professors.AnyAsync(p => p.DepartmentId == departmentId, cancellationToken);

        public async Task<bool> HasCoursesAsync(int departmentId, CancellationToken cancellationToken = default)
            => await _context.Courses.AnyAsync(c => c.DepartmentId == departmentId, cancellationToken);

        public async Task<bool> NameExistsInFacultyAsync(string name, int facultyId, int? excludeDepartmentId = null, CancellationToken cancellationToken = default)
            => await _dbSet.AnyAsync(d => d.Name == name
                && d.FacultyId == facultyId
                && (excludeDepartmentId == null || d.Id != excludeDepartmentId), cancellationToken);
    }
}
