using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TScheduleConfig : IEntityTypeConfiguration<TSchedule>
    {
        public void Configure(EntityTypeBuilder<TSchedule> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__T_Schedu__3214EC07C55FD541");
        }
    }
}
