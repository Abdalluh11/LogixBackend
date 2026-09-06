
using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    
    public class WhInventoriesDetailConfig : IEntityTypeConfiguration<WhInventoriesDetail>
    {
       
        public void Configure(EntityTypeBuilder<WhInventoriesDetail> entity)
        {
            entity.ToTable("WH_Inventories_Detailes");

            entity.Property(e => e.Id).HasColumnName("ID");

            entity.Property(e => e.CreatedOn)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.Deficit).HasColumnType("decimal(18, 3)");

            entity.Property(e => e.IdM).HasColumnName("ID_M");

            entity.Property(e => e.Increase).HasColumnType("decimal(18, 3)");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

            entity.Property(e => e.ItemId).HasColumnName("Item_ID");

            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

            entity.Property(e => e.QtyCurrent)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("Qty_Current");

            entity.Property(e => e.QtyReal)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("Qty_Real");

            entity.Property(e => e.TotalCost)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Total_Cost");

            entity.Property(e => e.UnitCost)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Unit_Cost");

            entity.Property(e => e.UnitId).HasColumnName("Unit_ID");
        }
    } 
}