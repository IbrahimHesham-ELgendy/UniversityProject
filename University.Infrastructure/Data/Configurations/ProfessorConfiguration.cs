using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using University.Core.Entities;

namespace University.Infrastructure.Data.Configurations
{
    public class ProfessorConfiguration : IEntityTypeConfiguration<Professor>
    {
        public void Configure(EntityTypeBuilder<Professor> builder)
        {
            builder.HasIndex(p => p.ApplicationUserId).IsUnique();

            builder.HasOne(p => p.ApplicationUser)
                .WithOne(u => u.Professor)
                .HasForeignKey<Professor>(p => p.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.Department)
                .WithMany(d => d.Professors)
                .HasForeignKey(p => p.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
