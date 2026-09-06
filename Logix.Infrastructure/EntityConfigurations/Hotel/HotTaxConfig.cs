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
    public class HotTaxConfig : IEntityTypeConfiguration<HotTax>
    {
        public void Configure(EntityTypeBuilder<HotTax> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__Hot_Tax__3214EC27F06ADC1E");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
        }
    }
}
