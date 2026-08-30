using University.Core.Entities;

namespace University.Core.Interfaces
{
    public interface IClassroomRepository : IRepository<Classroom>
    {
        Task<bool> HasConflictAsync(int classroomId, DayOfWeek day, TimeOnly startTime, TimeOnly endTime, int? excludeScheduleId = null, CancellationToken cancellationToken = default);
        Task<bool> HasFutureSchedulesAsync(int classroomId, CancellationToken cancellationToken = default);
        Task<bool> RoomExistsAsync(string building, int floor, string roomNumber, int? excludeClassroomId = null, CancellationToken cancellationToken = default);
        Task<Classroom?> GetByIdWithSchedulesAsync(int classroomId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Classroom>> GetFilteredAsync(string? building, int? minCapacity, int pageIndex, int pageSize, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Classroom>> GetAvailableAsync(DayOfWeek day, TimeOnly startTime, TimeOnly endTime, int? minCapacity, CancellationToken cancellationToken = default);
        Task<int> GetMaxEnrolledCountAsync(int classroomId, CancellationToken cancellationToken = default);
    }
}
