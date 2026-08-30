using Microsoft.EntityFrameworkCore;
using University.Core.Entities;
using University.Core.Enums;
using University.Core.Interfaces;
using University.Infrastructure.Data;

namespace University.Infrastructure.Repositories
{
    public class EnrollmentRepository : Repository<Enrollment>, IEnrollmentRepository
    {
        public EnrollmentRepository(AppDbContext context) : base(context) { }

        public async Task<Enrollment?> GetAsync(int studentId, int courseId, int semesterId, CancellationToken cancellationToken = default)
            => await _dbSet.FirstOrDefaultAsync(e => e.StudentId == studentId
                && e.CourseId == courseId
                && e.SemesterId == semesterId, cancellationToken);

        public async Task<bool> IsStudentEnrolledAsync(int studentId, int courseId, int semesterId, CancellationToken cancellationToken = default)
            => await _dbSet.AnyAsync(e => e.StudentId == studentId
                && e.CourseId == courseId
                && e.SemesterId == semesterId
                && e.Status != EnrollmentStatus.Dropped, cancellationToken);

        public async Task<int> GetTotalCreditHoursAsync(int studentId, int semesterId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Where(e => e.StudentId == studentId
                    && e.SemesterId == semesterId
                    && e.Status == EnrollmentStatus.Active)
                .SumAsync(e => e.Course.CreditHours, cancellationToken);

        public async Task<IReadOnlyList<Enrollment>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Where(e => e.StudentId == studentId)
                .Include(e => e.Course)
                .Include(e => e.Semester)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<Enrollment>> GetByStudentAndSemesterAsync(int studentId, int semesterId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Where(e => e.StudentId == studentId && e.SemesterId == semesterId)
                .Include(e => e.Course)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<Enrollment>> GetByCourseAndSemesterAsync(int courseId, int semesterId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Where(e => e.CourseId == courseId && e.SemesterId == semesterId)
                .Include(e => e.Student)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        public async Task<bool> HasCompletedCourseAsync(int studentId, int courseId, CancellationToken cancellationToken = default)
            => await _dbSet.AnyAsync(e => e.StudentId == studentId
                && e.CourseId == courseId
                && e.Status == EnrollmentStatus.Completed
                && e.Grade >= 60, cancellationToken);

        public async Task<IReadOnlyList<Enrollment>> GetBySemesterAsync(int semesterId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Where(e => e.SemesterId == semesterId)
                .Include(e => e.Student)
                    .ThenInclude(s => s.ApplicationUser)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Department)
                .Include(e => e.Semester)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        public void Update(Enrollment enrollment)
            => _context.Entry(enrollment).State = EntityState.Modified;
    }
}
