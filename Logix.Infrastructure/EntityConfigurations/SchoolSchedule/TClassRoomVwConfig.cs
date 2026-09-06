using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TClassRoomVwConfig : IEntityTypeConfiguration<TClassRoomVw>
    {
        public void Configure(EntityTypeBuilder<TClassRoomVw> entity)
        {
            entity.ToView("T_ClassRoom_VW");

        }
    }
}
