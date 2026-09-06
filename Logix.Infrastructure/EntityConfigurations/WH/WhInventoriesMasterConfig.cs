
using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    public class WhInventoriesMasterConfig : IEntityTypeConfiguration<WhInventoriesMaster>
    {
        
        public void Configure(EntityTypeBuilder<WhInventoriesMaster> entity)
        {
            entity.ToTable("WH_Inventories_Master");

            entity.Property(e => e.Id).HasColumnName("ID");

            entity.Property(e => e.BranchId).HasColumnName("Branch_ID");

            entity.Property(e => e.CreatedOn)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.Date).HasMaxLength(10);

            entity.Property(e => e.DateInventory)
                .HasMaxLength(10)
                .HasColumnName("Date_Inventory");

            entity.Property(e => e.DeliveryAccount).HasColumnName("Delivery_Account");

            entity.Property(e => e.EmpId).HasColumnName("Emp_ID");

            entity.Property(e => e.EndDate)
                .HasMaxLength(10)
                .HasColumnName("End_Date");

            entity.Property(e => e.FacilityId).HasColumnName("Facility_ID");

            entity.Property(e => e.FinYear).HasColumnName("Fin_year");

            entity.Property(e => e.FreezingTime)
                .HasColumnType("time(5)")
                .HasColumnName("Freezing_Time");

            entity.Property(e => e.InventoriesId).HasColumnName("Inventories_ID");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

            entity.Property(e => e.ReceivingAccount).HasColumnName("Receiving_Account");

            entity.Property(e => e.ReferenceNo).HasColumnName("Reference_No");

            entity.Property(e => e.StartDate)
                .HasMaxLength(10)
                .HasColumnName("Start_Date");

            entity.Property(e => e.StatusId).HasColumnName("Status_Id");

            entity.Property(e => e.TransTypeId).HasColumnName("Trans_Type_ID");
        }


    }
}
