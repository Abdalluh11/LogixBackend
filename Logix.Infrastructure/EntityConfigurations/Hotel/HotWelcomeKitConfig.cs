using iText.Commons.Bouncycastle.Asn1.Cms;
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
    public  class HotWelcomeKitConfig : IEntityTypeConfiguration<HotWelcomeKit>
    {
  

        public void Configure(EntityTypeBuilder<HotWelcomeKit> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__Hot_Welc__3214EC27151B95EF");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
        }
    }
}
