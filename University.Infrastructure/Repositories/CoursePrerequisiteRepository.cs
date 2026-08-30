using Microsoft.EntityFrameworkCore;
using University.Core.Entities;
using University.Core.Interfaces;
using University.Infrastructure.Data;

namespace University.Infrastructure.Repositories
{
    public class CoursePrerequisiteRepository
    : Repository<CoursePrerequisite>, ICoursePrerequisiteRepository
    {
        public CoursePrerequisiteRepository(AppDbContext context) : base(context) { }
        public async Task<IReadOnlyList<CoursePrerequisite>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken = default)
            => await _dbSet
                .Where(cp => cp.CourseId == courseId)
                .Include(cp => cp.PrerequisiteCourse)
                .ToListAsync(cancellationToken);
    }
}
