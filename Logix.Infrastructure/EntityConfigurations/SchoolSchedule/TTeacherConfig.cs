using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TTeacherConfig : IEntityTypeConfiguration<TTeacher>
    {
        public void Configure(EntityTypeBuilder<TTeacher> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__T_Teache__3214EC071F5A1F0E");
        }
    }
}
