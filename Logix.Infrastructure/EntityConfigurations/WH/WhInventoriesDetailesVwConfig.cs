using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    public class WhInventoriesDetailesVwConfig
     : IEntityTypeConfiguration<WhInventoriesDetailesVw>
    {
        public void Configure(EntityTypeBuilder<WhInventoriesDetailesVw> entity)
        {
            entity.HasNoKey();

            entity.ToView("WH_Inventories_Detailes_VW");

            entity.Property(e => e.AvgUnitCost)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("Avg_Unit_Cost");

            entity.Property(e => e.CreatedOn)
                .HasColumnType("datetime");

            entity.Property(e => e.Deficit)
                .HasColumnType("decimal(18, 3)");

            entity.Property(e => e.Id)
                .HasColumnName("ID");

            entity.Property(e => e.IdM)
                .HasColumnName("ID_M");

            entity.Property(e => e.Increase)
                .HasColumnType("decimal(18, 3)");

            entity.Property(e => e.ItemCode)
                .HasMaxLength(250)
                .HasColumnName("Item_Code");

            entity.Property(e => e.ItemId)
                .HasColumnName("Item_ID");

            entity.Property(e => e.ItemName)
                .HasMaxLength(2500)
                .HasColumnName("Item_Name");

            entity.Property(e => e.MisDeleted)
                .HasColumnName("MIsDeleted");

            entity.Property(e => e.ModifiedOn)
                .HasColumnType("datetime");

            entity.Property(e => e.QtyCurrent)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("Qty_Current");

            entity.Property(e => e.QtyReal)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("Qty_Real");

            entity.Property(e => e.ReferenceNo)
                .HasColumnName("Reference_No");

            entity.Property(e => e.TotalCost)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Total_Cost");

            entity.Property(e => e.TransTypeId)
                .HasColumnName("Trans_Type_ID");

            entity.Property(e => e.UnitCost)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Unit_Cost");

            entity.Property(e => e.UnitId)
                .HasColumnName("Unit_ID");

            entity.Property(e => e.UnitName)
                .HasMaxLength(150);
        }
    }
}
