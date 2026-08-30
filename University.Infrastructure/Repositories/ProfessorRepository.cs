using Microsoft.EntityFrameworkCore;
using University.Core.Entities;
using University.Core.Enums;
using University.Core.Interfaces;
using University.Infrastructure.Data;

namespace University.Infrastructure.Repositories
{
    public class ProfessorRepository : Repository<Professor>, IProfessorRepository
    {
        public ProfessorRepository(AppDbContext context) : base(context) { }

        public async Task<Professor?> GetByIdWithDetailsAsync(int professorId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Include(p => p.ApplicationUser)
                .Include(p => p.Department)
                .Include(p => p.Schedules)
                    .ThenInclude(s => s.Course)
                .FirstOrDefaultAsync(p => p.Id == professorId, cancellationToken);

        public async Task<Professor?> GetByApplicationUserIdAsync(string applicationUserId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Include(p => p.ApplicationUser)
                .FirstOrDefaultAsync(p => p.ApplicationUserId == applicationUserId, cancellationToken);

        public async Task<int> GetCourseCountForSemesterAsync(int professorId, int semesterId, CancellationToken cancellationToken = default)
            => await _context.Schedules
                .Where(s => s.ProfessorId == professorId && s.Course.SemesterId == semesterId)
                .Select(s => s.CourseId)
                .Distinct()
                .CountAsync(cancellationToken);

        public async Task<bool> HasScheduleConflictAsync(int professorId, DayOfWeek day, TimeOnly startTime, TimeOnly endTime, int? excludeScheduleId = null, CancellationToken cancellationToken = default)
            => await _context.Schedules
                .Where(s => s.ProfessorId == professorId
                    && s.Day == day
                    && (excludeScheduleId == null || s.Id != excludeScheduleId)
                    && s.StartTime < endTime
                    && startTime < s.EndTime)
                .AnyAsync(cancellationToken);

        public async Task<bool> HasFutureSchedulesAsync(int professorId, CancellationToken cancellationToken = default)
            => await _context.Schedules
                .Where(s => s.ProfessorId == professorId && s.Course.Semester.EndDate >= DateTime.UtcNow)
                .AnyAsync(cancellationToken);

        public async Task<IReadOnlyList<Professor>> GetFilteredAsync(int? departmentId, ProfessorRank? rank, bool? isActive, int pageIndex, int pageSize, CancellationToken cancellationToken = default)
            => await _dbSet
           .Include(p => p.ApplicationUser)
           .Include(p => p.Department)
           .Where(p => (!departmentId.HasValue || p.DepartmentId == departmentId) &&
                       (!rank.HasValue || p.Rank == rank) &&
                       (!isActive.HasValue || p.IsActive == isActive))
           .AsNoTracking()
           .OrderBy(p => p.ApplicationUser.LastName)
           .Skip((pageIndex - 1) * pageSize)
           .Take(pageSize)
           .ToListAsync(cancellationToken);
    }
}
