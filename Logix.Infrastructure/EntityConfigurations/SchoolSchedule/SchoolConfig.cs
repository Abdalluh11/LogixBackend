using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class SchoolConfig : IEntityTypeConfiguration<TSchool>
    {
        public void Configure(EntityTypeBuilder<TSchool> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__T_School__3214EC078EC0B7EE");

            entity.Property(e => e.AcademicYear).HasDefaultValueSql("((2026)-(2027))");
        }
    }
}
