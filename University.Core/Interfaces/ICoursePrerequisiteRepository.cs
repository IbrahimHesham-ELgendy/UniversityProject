using University.Core.Entities;

namespace University.Core.Interfaces
{
    public interface ICoursePrerequisiteRepository : IRepository<CoursePrerequisite>
    {
        Task<IReadOnlyList<CoursePrerequisite>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken = default);
    }
}
