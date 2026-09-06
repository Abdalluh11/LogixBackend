using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TTimeSlotVwConfig : IEntityTypeConfiguration<TTimeSlotVw>
    {
        public void Configure(EntityTypeBuilder<TTimeSlotVw> entity)
        {
            entity.ToView("T_TimeSlot_VW");

            //entity.Property(e => e.Id).ValueGeneratedOnAdd();
        }
    }
}
