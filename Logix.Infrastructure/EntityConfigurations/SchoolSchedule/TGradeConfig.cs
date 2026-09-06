using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TGradeConfig : IEntityTypeConfiguration<TGrade>
    {
        public void Configure(EntityTypeBuilder<TGrade> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__T_Grades__3214EC0725C92845");
        }
    }
}
