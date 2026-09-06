using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysSystemConfig : IEntityTypeConfiguration<SysSystem>
    {
        public void Configure(EntityTypeBuilder<SysSystem> entity)
        {
            entity.Property(e => e.SystemId).ValueGeneratedNever();

            entity.Property(e => e.Isdel).HasDefaultValueSql("((0))");
            
            entity.Property(e => e.IsCore).HasDefaultValue()
                .IsRequired(true);
          
        }
    }
    
}
