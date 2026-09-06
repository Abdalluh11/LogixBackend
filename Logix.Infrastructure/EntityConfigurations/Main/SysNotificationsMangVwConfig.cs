using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysNotificationsMangVwConfig : IEntityTypeConfiguration<SysNotificationsMangVw>
    {
        public void Configure(EntityTypeBuilder<SysNotificationsMangVw> entity)
        {
            entity.ToView("Sys_Notifications_Mang_VW");
        }
    }
}
