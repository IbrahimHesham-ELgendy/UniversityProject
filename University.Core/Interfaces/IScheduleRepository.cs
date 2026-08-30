using University.Core.Entities;

namespace University.Core.Interfaces
{
    public interface IScheduleRepository : IRepository<Schedule>
    {
        Task<Schedule?> GetByIdWithDetailsAsync(int scheduleId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Schedule>> GetByProfessorIdAsync(int professorId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Schedule>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Schedule>> GetByClassroomIdAsync(int classroomId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Schedule>> GetByProfessorAndSemesterAsync(int professorId, int semesterId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Schedule>> GetFilteredAsync(int? semesterId, int? departmentId, int? professorId, int? classroomId, DayOfWeek? day, int pageIndex, int pageSize, CancellationToken cancellationToken = default);
    }
}
