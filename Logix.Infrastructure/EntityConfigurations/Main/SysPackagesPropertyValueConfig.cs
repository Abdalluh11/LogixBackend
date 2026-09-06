using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysPackagesPropertyValueConfig : IEntityTypeConfiguration<SysPackagesPropertyValue>
    {
        public void Configure(EntityTypeBuilder<SysPackagesPropertyValue> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
        }
    }
}
