using University.Core.Entities;

namespace University.Core.Interfaces
{
    public interface IEnrollmentRepository : IRepository<Enrollment>
    {
        Task<Enrollment?> GetAsync(int studentId, int courseId, int semesterId, CancellationToken cancellationToken = default);
        Task<bool> IsStudentEnrolledAsync(int studentId, int courseId, int semesterId, CancellationToken cancellationToken = default);
        Task<int> GetTotalCreditHoursAsync(int studentId, int semesterId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Enrollment>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Enrollment>> GetByStudentAndSemesterAsync(int studentId, int semesterId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Enrollment>> GetByCourseAndSemesterAsync(int courseId, int semesterId, CancellationToken cancellationToken = default);
        Task<bool> HasCompletedCourseAsync(int studentId, int courseId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Enrollment>> GetBySemesterAsync(int semesterId, CancellationToken cancellationToken = default);
        void Update(Enrollment enrollment);
    }
}
