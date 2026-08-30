using Microsoft.EntityFrameworkCore.Storage;
using University.Core.Interfaces;
using University.Infrastructure.Data;

namespace University.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private readonly Dictionary<Type, Object> _repositories;
        public IStudentRepository Students { get; private set; }
        public IProfessorRepository Professors { get; private set; }
        public IDepartmentRepository Departments { get; private set; }
        public IFacultyRepository Faculties { get; private set; }
        public ICourseRepository Courses { get; private set; }
        public ICoursePrerequisiteRepository CoursePrerequisites { get; private set; }
        public ISemesterRepository Semesters { get; private set; }
        public IEnrollmentRepository Enrollments { get; private set; }
        public IClassroomRepository Classrooms { get; private set; }
        public IScheduleRepository Schedules { get; private set; }

        public UnitOfWork(
            AppDbContext context,
            IStudentRepository students,
            IProfessorRepository professors,
            IDepartmentRepository departments,
            IFacultyRepository faculties,
            ICourseRepository courses,
            ICoursePrerequisiteRepository CoursePrerequisites,
            ISemesterRepository semesters,
            IEnrollmentRepository enrollments,
            IClassroomRepository classrooms,
            IScheduleRepository schedules)
        {
            _context = context;
            Students = students;
            Professors = professors;
            Departments = departments;
            Faculties = faculties;
            Courses = courses;
            CoursePrerequisites = CoursePrerequisites;
            Semesters = semesters;
            Enrollments = enrollments;
            Classrooms = classrooms;
            Schedules = schedules;
        }

        public IRepository<T> Repository<T>() where T : class
        {
            var Type = typeof(T);
            if (!_repositories.ContainsKey(Type))
            {
                var RepositoryInstance = new Repository<T>(_context);
                _repositories.Add(Type, RepositoryInstance);
            }
            return (IRepository<T>)_repositories[Type];
        }
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => await _context.SaveChangesAsync(cancellationToken);
        public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
            => await _context.Database.BeginTransactionAsync(cancellationToken);
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
