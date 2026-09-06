using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysNotificationsVwConfig : IEntityTypeConfiguration<SysNotificationsVw>
    {
        public void Configure(EntityTypeBuilder<SysNotificationsVw> entity)
        {
            entity.ToView("Sys_Notifications_VW");
        }
    }
}
