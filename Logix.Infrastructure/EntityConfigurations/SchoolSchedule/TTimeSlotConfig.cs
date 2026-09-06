using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TTimeSlotConfig : IEntityTypeConfiguration<TTimeSlot>
    {
        public void Configure(EntityTypeBuilder<TTimeSlot> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__T_TimeSl__3214EC07F1F22C00");

        }


    }
}
