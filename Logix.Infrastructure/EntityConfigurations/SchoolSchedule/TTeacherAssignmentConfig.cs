using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TTeacherAssignmentConfig : IEntityTypeConfiguration<TTeacherAssignment>
    {
        public void Configure(EntityTypeBuilder<TTeacherAssignment> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__T_Teache__3214EC078CA78D8D");
        }
    }
}
