using Microsoft.EntityFrameworkCore;
using University.Core.Entities;
using University.Core.Interfaces;
using University.Infrastructure.Data;

namespace University.Infrastructure.Repositories
{
    public class ScheduleRepository : Repository<Schedule>, IScheduleRepository
    {
        public ScheduleRepository(AppDbContext context) : base(context) { }

        public async Task<Schedule?> GetByIdWithDetailsAsync(int scheduleId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Include(s => s.Course)
                .Include(s => s.Professor)
                    .ThenInclude(p => p.ApplicationUser)
                .Include(s => s.Classroom)
                .FirstOrDefaultAsync(s => s.Id == scheduleId, cancellationToken);

        public async Task<IReadOnlyList<Schedule>> GetByProfessorIdAsync(int professorId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Where(s => s.ProfessorId == professorId)
                .Include(s => s.Course)
                .Include(s => s.Classroom)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<Schedule>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Where(s => s.CourseId == courseId)
                .Include(s => s.Professor)
                .Include(s => s.Classroom)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<Schedule>> GetByClassroomIdAsync(int classroomId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Where(s => s.ClassroomId == classroomId)
                .Include(s => s.Course)
                .Include(s => s.Professor)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<Schedule>> GetByProfessorAndSemesterAsync(int professorId, int semesterId, CancellationToken cancellationToken = default)
            => await _dbSet
           .Where(s => s.ProfessorId == professorId && s.Course.SemesterId == semesterId)
           .Include(s => s.Course)
           .Include(s => s.Classroom)
           .AsNoTracking()
           .OrderBy(s => s.Day)
           .ThenBy(s => s.StartTime)
           .ToListAsync(cancellationToken);

        public async Task<IReadOnlyList<Schedule>> GetFilteredAsync(int? semesterId, int? departmentId, int? professorId, int? classroomId, DayOfWeek? day, int pageIndex, int pageSize, CancellationToken cancellationToken = default)
            => await _dbSet
                .Include(s => s.Course)
                    .ThenInclude(c => c.Department)
                .Include(s => s.Course)
                    .ThenInclude(c => c.Semester)
                .Include(s => s.Professor)
                    .ThenInclude(p => p.ApplicationUser)
                .Include(s => s.Classroom)
                .Where(s =>
                    (!semesterId.HasValue || s.Course.SemesterId == semesterId) &&
                    (!departmentId.HasValue || s.Course.DepartmentId == departmentId) &&
                    (!professorId.HasValue || s.ProfessorId == professorId) &&
                    (!classroomId.HasValue || s.ClassroomId == classroomId) &&
                    (!day.HasValue || s.Day == day))
                .AsNoTracking()
                .OrderBy(s => s.Day)
                    .ThenBy(s => s.StartTime)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
    }
}
