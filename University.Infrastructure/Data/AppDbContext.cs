using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using University.Core.Entities;
using University.Core.Identity;

namespace University.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students { get; set; } = null!;
    public DbSet<Professor> Professors { get; set; } = null!;
    public DbSet<Department> Departments { get; set; } = null!;
    public DbSet<Faculty> Faculties { get; set; } = null!;
    public DbSet<Course> Courses { get; set; } = null!;
    public DbSet<Semester> Semesters { get; set; } = null!;
    public DbSet<Enrollment> Enrollments { get; set; } = null!;
    public DbSet<Classroom> Classrooms { get; set; } = null!;
    public DbSet<Schedule> Schedules { get; set; } = null!;
    public DbSet<CoursePrerequisite> CoursePrerequisites { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        builder.Entity<Student>().HasQueryFilter(s => !s.IsDeleted);
        builder.Entity<Professor>().HasQueryFilter(p => !p.IsDeleted);
        builder.Entity<Department>().HasQueryFilter(d => !d.IsDeleted);
        builder.Entity<Faculty>().HasQueryFilter(f => !f.IsDeleted);
        builder.Entity<Course>().HasQueryFilter(c => !c.IsDeleted);
        builder.Entity<Semester>().HasQueryFilter(s => !s.IsDeleted);
        builder.Entity<Classroom>().HasQueryFilter(c => !c.IsDeleted);
        builder.Entity<Schedule>().HasQueryFilter(s => !s.IsDeleted);
    }
}
