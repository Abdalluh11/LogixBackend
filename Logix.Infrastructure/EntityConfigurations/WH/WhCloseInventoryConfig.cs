using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    public class WhCloseInventoryConfig : IEntityTypeConfiguration<WhCloseInventory>
    {
        public void Configure(EntityTypeBuilder<WhCloseInventory> entity)
        {

            entity.ToTable("WH_Close_Inventory");

            entity.Property(e => e.Id).HasColumnName("ID");

            entity.Property(e => e.CloseDate)
                .HasMaxLength(10)
                .HasColumnName("Close_Date");

            entity.Property(e => e.CreatedOn)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.CurFinYear).HasColumnName("Cur_Fin_year");

            entity.Property(e => e.FacilityId).HasColumnName("Facility_ID");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

            entity.Property(e => e.NewFinYear).HasColumnName("New_Fin_year");

            entity.Property(e => e.OpenDate)
                .HasMaxLength(10)
                .HasColumnName("Open_Date");


        }
    }
}
