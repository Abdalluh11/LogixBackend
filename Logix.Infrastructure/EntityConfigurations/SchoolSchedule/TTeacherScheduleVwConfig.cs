using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TTeacherScheduleVwConfig : IEntityTypeConfiguration<TTeacherScheduleVw>
    {
        public void Configure(EntityTypeBuilder<TTeacherScheduleVw> entity)
        {
            entity.ToView("T_TeacherSchedule_VW");
        }
    }
}
