using Microsoft.EntityFrameworkCore.Storage;

namespace University.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IStudentRepository Students { get; }
        IProfessorRepository Professors { get; }
        IDepartmentRepository Departments { get; }
        IFacultyRepository Faculties { get; }
        ICourseRepository Courses { get; }
        ICoursePrerequisiteRepository CoursePrerequisites { get; }
        ISemesterRepository Semesters { get; }
        IEnrollmentRepository Enrollments { get; }
        IClassroomRepository Classrooms { get; }
        IScheduleRepository Schedules { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    }
}
