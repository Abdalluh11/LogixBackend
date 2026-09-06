using Logix.Domain.Hotel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Infrastructure.EntityConfigurations.Hotel
{
    public class HotWaitlistConfig : IEntityTypeConfiguration<HotWaitlist>
    {


        public void Configure(EntityTypeBuilder<HotWaitlist> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__Hot_Wait__3214EC27634F2742");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            entity.Property(e => e.WaitlistDate).HasDefaultValueSql("(getdate())");
        }

    }
    
}
