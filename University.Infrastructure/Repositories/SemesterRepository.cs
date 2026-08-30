using Microsoft.EntityFrameworkCore;
using University.Core.Entities;
using University.Core.Enums;
using University.Core.Interfaces;
using University.Infrastructure.Data;

namespace University.Infrastructure.Repositories
{
    public class SemesterRepository : Repository<Semester>, ISemesterRepository
    {
        public SemesterRepository(AppDbContext context) : base(context) { }

        public async Task<Semester?> GetActiveSemesterAsync(CancellationToken cancellationToken = default)
            => await _dbSet.FirstOrDefaultAsync(s => s.IsActive, cancellationToken);

        public async Task<IReadOnlyList<Semester>> GetFilteredAsync(bool? isActive, SemesterType? type, int pageIndex, int pageSize, CancellationToken cancellationToken = default)
          => await _dbSet
          .Where(s => (!isActive.HasValue || s.IsActive == isActive.Value)
                 && (!type.HasValue || s.Type == type.Value))
          .Include(s => s.Courses)
          .Include(s => s.Enrollments)
          .AsNoTracking()
          .OrderByDescending(s => s.StartDate)
          .Skip((pageIndex - 1) * pageSize)
          .Take(pageSize)
          .ToListAsync(cancellationToken);

        public async Task<bool> HasOpenSemesterAsync(CancellationToken cancellationToken = default)
            => await _dbSet.AnyAsync(s => s.IsActive, cancellationToken);

        public async Task<bool> HasCoursesAsync(int semesterId, CancellationToken cancellationToken = default)
            => await _context.Courses.AnyAsync(c => c.SemesterId == semesterId, cancellationToken);

        public async Task<bool> HasEnrollmentsAsync(int semesterId, CancellationToken cancellationToken = default)
            => await _context.Enrollments.AnyAsync(e => e.SemesterId == semesterId, cancellationToken);

        public async Task<bool> IsRegistrationOpenAsync(int semesterId, CancellationToken cancellationToken = default)
        {
            var semester = await _dbSet.FindAsync(new object[] { semesterId }, cancellationToken);
            if (semester is null) return false;

            var now = DateTime.UtcNow;
            return now >= semester.RegistrationStartDate && now <= semester.RegistrationEndDate;
        }
    }
}
