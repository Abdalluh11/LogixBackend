using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TSubjectConfig : IEntityTypeConfiguration<TSubject>
    {
        public void Configure(EntityTypeBuilder<TSubject> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__T_Subjec__3214EC07A76BC937");
        }
    }
}
