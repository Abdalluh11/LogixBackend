using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TClassScheduleVwConfig : IEntityTypeConfiguration<TClassScheduleVw>
    {
        public void Configure(EntityTypeBuilder<TClassScheduleVw> entity)
        {
            entity.ToView("T_ClassSchedule_VW");
        }
    }
}
