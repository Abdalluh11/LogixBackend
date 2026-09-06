using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TClassRoomConfig : IEntityTypeConfiguration<TClassRoom>
    {
        public void Configure(EntityTypeBuilder<TClassRoom> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__T_ClassR__3214EC0742E03749");

        }
    }
}
