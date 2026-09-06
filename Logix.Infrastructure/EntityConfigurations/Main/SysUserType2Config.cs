using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysUserType2Config : IEntityTypeConfiguration<SysUserType2>
    {
        public void Configure(EntityTypeBuilder<SysUserType2> entity)
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        }
    }
}
