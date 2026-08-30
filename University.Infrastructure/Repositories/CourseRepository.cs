using Microsoft.EntityFrameworkCore;
using University.Core.Entities;
using University.Core.Enums;
using University.Core.Interfaces;
using University.Infrastructure.Data;

namespace University.Infrastructure.Repositories
{
    public class CourseRepository : Repository<Course>, ICourseRepository
    {
        public CourseRepository(AppDbContext context) : base(context) { }

        public async Task<Course?> GetByIdWithDetailsAsync(int courseId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Include(c => c.Department)
                .Include(c => c.Semester)
                .Include(c => c.Prerequisites)
                    .ThenInclude(p => p.PrerequisiteCourse)
                .FirstOrDefaultAsync(c => c.Id == courseId, cancellationToken);

        public async Task<Course?> GetByCodeAsync(string code, int semesterId, CancellationToken cancellationToken = default)
            => await _dbSet.FirstOrDefaultAsync(c => c.Code == code && c.SemesterId == semesterId, cancellationToken);

        public async Task<bool> CodeExistsInSemesterAsync(string code, int semesterId, int? excludeCourseId = null, CancellationToken cancellationToken = default)
            => await _dbSet.AnyAsync(c => c.Code == code
                && c.SemesterId == semesterId
                && (excludeCourseId == null || c.Id != excludeCourseId), cancellationToken);

        public async Task<bool> HasEnrollmentsAsync(int courseId, CancellationToken cancellationToken = default)
            => await _context.Enrollments.AnyAsync(e => e.CourseId == courseId, cancellationToken);

        public async Task<bool> IsPrerequisiteForAnotherCourseAsync(int courseId, CancellationToken cancellationToken = default)
            => await _context.Set<CoursePrerequisite>().AnyAsync(cp => cp.PrerequisiteCourseId == courseId, cancellationToken);

        public async Task<bool> HasCompletedPrerequisitesAsync(int studentId, int courseId, CancellationToken cancellationToken = default)
        {
            var prerequisiteIds = await _context.Set<CoursePrerequisite>()
                .Where(cp => cp.CourseId == courseId)
                .Select(cp => cp.PrerequisiteCourseId)
                .ToListAsync(cancellationToken);

            if (!prerequisiteIds.Any())
                return true;

            var completedCourseIds = await _context.Enrollments
                .Where(e => e.StudentId == studentId
                    && e.Status == EnrollmentStatus.Completed
                    && e.Grade != null
                    && e.Grade >= 60) // Passing grade threshold
                .Select(e => e.CourseId)
                .ToListAsync(cancellationToken);

            return prerequisiteIds.All(id => completedCourseIds.Contains(id));
        }

        public async Task<IReadOnlyList<Course>> GetPrerequisitesAsync(int courseId, CancellationToken cancellationToken = default)
            => await _context.Set<CoursePrerequisite>()
                .Where(cp => cp.CourseId == courseId)
                .Select(cp => cp.PrerequisiteCourse)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        public async Task<int> GetEnrolledCountAsync(int courseId, int semesterId, CancellationToken cancellationToken = default)
            => await _context.Enrollments
                .CountAsync(e => e.CourseId == courseId
                    && e.SemesterId == semesterId
                    && e.Status == EnrollmentStatus.Active, cancellationToken);

        public async Task<IReadOnlyList<Course>> GetByDepartmentIdAsync(int departmentId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Where(c => c.DepartmentId == departmentId)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<Course>> GetFilteredAsync(int? departmentId, int? semesterId, bool? isFull, int pageIndex, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = _dbSet
                .Include(c => c.Department)
                .Include(c => c.Semester)
                .Include(c => c.Enrollments)
                .Include(c => c.Prerequisites)
                    .ThenInclude(p => p.PrerequisiteCourse)
                .Where(c =>
                    (!departmentId.HasValue || c.DepartmentId == departmentId) &&
                    (!semesterId.HasValue || c.SemesterId == semesterId));

            if (isFull.HasValue)
            {
                query = isFull.Value
                    ? query.Where(c => c.Enrollments.Count(e =>
                        e.Status == EnrollmentStatus.Active) >= c.Capacity)
                    : query.Where(c => c.Enrollments.Count(e =>
                        e.Status == EnrollmentStatus.Active) < c.Capacity);
            }

            return await query
                .AsNoTracking()
                .OrderBy(c => c.Code)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
        }
    }
}
