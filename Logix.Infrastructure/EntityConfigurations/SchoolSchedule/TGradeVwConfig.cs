using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TGradeVwConfig : IEntityTypeConfiguration<TGradeVw>
    {
        public void Configure(EntityTypeBuilder<TGradeVw> entity)
        {
            entity.ToView("T_Grade_VW");
        }
    }
}
