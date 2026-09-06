using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TScheduleFullVwConfig : IEntityTypeConfiguration<TScheduleFullVw>
    {
        public void Configure(EntityTypeBuilder<TScheduleFullVw> entity)
        {
            entity.ToView("T_ScheduleFull_VW");
        }
    }
}
