
using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    //,
       public class WhInventorySectionConfig : IEntityTypeConfiguration<WhInventorySection>
        {
       
            public void Configure(EntityTypeBuilder<WhInventorySection> entity)
            {

                entity.ToTable("WH_Inventory_Sections");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.CreatedOn)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.InventoryId).HasColumnName("Inventory_ID");

                entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

                entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

                entity.Property(e => e.Name).HasMaxLength(250);

                entity.Property(e => e.Name2).HasMaxLength(250);

                entity.Property(e => e.Rate).HasColumnType("decimal(18, 8)");
              
            }
        }
}
