using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    public class WhItemsInventoryConfig : IEntityTypeConfiguration<WhItemsInventory>
    {
        public void Configure(EntityTypeBuilder<WhItemsInventory> entity)
        {
            entity.ToTable("WH_Items_Inventory");

            entity.Property(e => e.Id).HasColumnName("ID");

            entity.Property(e => e.AvgUnitCost)
                .HasColumnType("decimal(18, 10)")
                .HasColumnName("Avg_Unit_Cost");

            entity.Property(e => e.CreatedOn)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.InventoryId).HasColumnName("Inventory_ID");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

            entity.Property(e => e.ItemId).HasColumnName("Item_ID");

            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

            entity.Property(e => e.ReOrderLevel)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Re_order_Level");

            entity.Property(e => e.ReOrderQty)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Re_order_Qty");

            entity.Property(e => e.RequestType).HasColumnName("Request_Type");
        }
    }
}
