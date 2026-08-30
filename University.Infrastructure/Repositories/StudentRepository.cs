using Microsoft.EntityFrameworkCore;
using University.Core.Entities;
using University.Core.Enums;
using University.Core.Interfaces;
using University.Infrastructure.Data;

namespace University.Infrastructure.Repositories
{
    public class StudentRepository : Repository<Student>, IStudentRepository
    {
        public StudentRepository(AppDbContext context) : base(context) { }

        public async Task<Student?> GetByIdWithDetailsAsync(int studentId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Include(s => s.ApplicationUser)
                .Include(s => s.Department)
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                .FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);

        public async Task<Student?> GetByApplicationUserIdAsync(string applicationUserId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Include(s => s.ApplicationUser)
                .FirstOrDefaultAsync(s => s.ApplicationUserId == applicationUserId, cancellationToken);

        public async Task<Student?> GetByNationalIdAsync(string nationalId, CancellationToken cancellationToken = default)
            => await _dbSet.FirstOrDefaultAsync(s => s.NationalId == nationalId, cancellationToken);

        public async Task<bool> HasActiveEnrollmentsAsync(int studentId, CancellationToken cancellationToken = default)
            => await _context.Enrollments
                .AnyAsync(e => e.StudentId == studentId && e.Status == EnrollmentStatus.Active, cancellationToken);

        public async Task<IReadOnlyList<Student>> GetByDepartmentIdAsync(int departmentId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Where(s => s.DepartmentId == departmentId)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<Student>> GetFilteredAsync(int? departmentId, StudentLevel? level, StudentStatus? status, int pageIndex, int pageSize, CancellationToken cancellationToken = default)

            => await _dbSet
            .Include(s => s.ApplicationUser)
            .Include(s => s.Department)
            .Where(s => (!departmentId.HasValue || s.DepartmentId == departmentId) &&
                  (!level.HasValue || s.Level == level) &&
                  (!status.HasValue || s.Status == status))
            .AsNoTracking()
            .OrderBy(s => s.ApplicationUser.LastName)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }
}
