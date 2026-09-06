
using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    public class WhInventorySectionsVwsConfig : IEntityTypeConfiguration<WhInventorySectionsVw>
    {
        public void Configure(EntityTypeBuilder<WhInventorySectionsVw> entity)
        {
            entity.HasNoKey();

            entity.ToView("WH_Inventory_Sections_VW");

            entity.Property(e => e.Id).HasColumnName("ID");

            entity.Property(e => e.InventoryId).HasColumnName("Inventory_ID");

            entity.Property(e => e.InventoryName).HasMaxLength(50);

            entity.Property(e => e.Name).HasMaxLength(250);

            entity.Property(e => e.Name2).HasMaxLength(250);

            entity.Property(e => e.Rate).HasColumnType("decimal(18, 8)");
        }
    }

}