using Microsoft.EntityFrameworkCore;
using University.Core.Entities;
using University.Core.Enums;
using University.Core.Interfaces;
using University.Infrastructure.Data;

namespace University.Infrastructure.Repositories
{
    public class ClassroomRepository : Repository<Classroom>, IClassroomRepository
    {
        public ClassroomRepository(AppDbContext context) : base(context) { }

        public async Task<bool> HasConflictAsync(int classroomId, DayOfWeek day, TimeOnly startTime, TimeOnly endTime, int? excludeScheduleId = null, CancellationToken cancellationToken = default)
            => await _context.Schedules
                .Where(s => s.ClassroomId == classroomId
                    && s.Day == day
                    && (excludeScheduleId == null || s.Id != excludeScheduleId)
                    && s.StartTime < endTime
                    && startTime < s.EndTime)
                .AnyAsync(cancellationToken);

        public async Task<bool> HasFutureSchedulesAsync(int classroomId, CancellationToken cancellationToken = default)
            => await _context.Schedules
                .Where(s => s.ClassroomId == classroomId && s.Course.Semester.EndDate >= DateTime.UtcNow)
                .AnyAsync(cancellationToken);

        public async Task<bool> RoomExistsAsync(string building, int floor, string roomNumber, int? excludeClassroomId = null, CancellationToken cancellationToken = default)
            => await _dbSet.AnyAsync(c => c.Building == building &&
                                     c.Floor == floor &&
                                     c.RoomNumber == roomNumber &&
                                     (excludeClassroomId == null || c.Id != excludeClassroomId),
                                     cancellationToken);

        public async Task<Classroom?> GetByIdWithSchedulesAsync(int classroomId, CancellationToken cancellationToken = default)
            => await _dbSet.Include(c => c.Schedules)
                           .ThenInclude(s => s.Course)
                           .Include(c => c.Schedules)
                           .ThenInclude(s => s.Professor)
                           .ThenInclude(p => p.ApplicationUser)
                           .FirstOrDefaultAsync(c => c.Id == classroomId, cancellationToken);

        public async Task<IReadOnlyList<Classroom>> GetFilteredAsync(string? building, int? minCapacity, int pageIndex, int pageSize, CancellationToken cancellationToken = default)
            => await _dbSet.Where(c => (building == null || c.Building == building) &&
                                 (minCapacity == null || c.Capacity >= minCapacity))
                           .AsNoTracking()
                           .OrderBy(c => c.Building)
                           .ThenBy(c => c.Floor)
                           .ThenBy(c => c.RoomNumber)
                           .Skip((pageIndex - 1) * pageSize)
                           .Take(pageSize)
                           .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<Classroom>> GetAvailableAsync(DayOfWeek day, TimeOnly startTime, TimeOnly endTime, int? minCapacity, CancellationToken cancellationToken = default)
        {
            var busyClassroomIds = await _context.Schedules.Where(s => s.Day == day &&
                                                                  s.StartTime < endTime &&
                                                                  startTime < s.EndTime)
                                                           .Select(s => s.ClassroomId)
                                                           .Distinct()
                                                           .ToListAsync(cancellationToken);

            return await _dbSet.Where(c => !busyClassroomIds.Contains(c.Id) &&
                                     (minCapacity == null || c.Capacity >= minCapacity))
                               .AsNoTracking()
                               .OrderBy(c => c.Capacity)
                               .ToListAsync(cancellationToken);
        }

        public async Task<int> GetMaxEnrolledCountAsync(int classroomId, CancellationToken cancellationToken = default)
        {
            var counts = await _context.Schedules.Where(s => s.ClassroomId == classroomId)
                                                 .Select(s => _context.Enrollments
                                                 .Count(e => e.CourseId == s.CourseId &&
                                                        e.SemesterId == s.Course.SemesterId &&
                                                        e.Status == EnrollmentStatus.Active))
                                                 .ToListAsync(cancellationToken);

            return counts.Any() ? counts.Max() : 0;
        }
    }
}
