
using Logix.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
   
    public class WhCloseInventoryVwsConfig : IEntityTypeConfiguration<WhCloseInventoryVw>
    {
        public void Configure(EntityTypeBuilder<WhCloseInventoryVw> entity)
        {
            entity.HasNoKey();

            entity.ToView("WH_Close_Inventory_VW");

            entity.Property(e => e.CloseDate)
                .HasMaxLength(10)
                .HasColumnName("Close_Date");

            entity.Property(e => e.CurFinYear).HasColumnName("Cur_Fin_year");

            entity.Property(e => e.CurFinYearName).HasColumnName("Cur_Fin_year_Name");

            entity.Property(e => e.FacilityId).HasColumnName("Facility_ID");

            entity.Property(e => e.Id).HasColumnName("ID");

            entity.Property(e => e.NewFinYear).HasColumnName("New_Fin_year");

            entity.Property(e => e.NewFinYearName).HasColumnName("New_Fin_year_Name");

            entity.Property(e => e.OpenDate)
                .HasMaxLength(10)
                .HasColumnName("Open_Date");

            entity.Property(e => e.UserFullname)
                .HasMaxLength(50)
                .HasColumnName("USER_FULLNAME");
        }
    }
}
