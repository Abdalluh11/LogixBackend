
using Logix.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    public class WhInventoriesMasterVwsConfig : IEntityTypeConfiguration<WhInventoriesMasterVw>
    {
        public void Configure(EntityTypeBuilder<WhInventoriesMasterVw> entity)
        {
            entity.HasNoKey();

            entity.ToView("WH_Inventories_Master_VW");

            entity.Property(e => e.BraName).HasColumnName("BRA_NAME");

            entity.Property(e => e.BranchId).HasColumnName("Branch_ID");

            entity.Property(e => e.Date).HasMaxLength(10);

            entity.Property(e => e.DateInventory)
                .HasMaxLength(10)
                .HasColumnName("Date_Inventory");

            entity.Property(e => e.DeliveryAccountCode)
                .HasMaxLength(50)
                .HasColumnName("Delivery_Account_Code");

            entity.Property(e => e.DeliveryAccountId).HasColumnName("Delivery_Account_ID");

            entity.Property(e => e.DeliveryAccountName)
                .HasMaxLength(255)
                .HasColumnName("Delivery_Account_Name");

            entity.Property(e => e.DeliveryAccountName2)
                .HasMaxLength(255)
                .HasColumnName("Delivery_Account_Name2");

            entity.Property(e => e.EmpCode)
                .HasMaxLength(50)
                .HasColumnName("Emp_Code");

            entity.Property(e => e.EmpId).HasColumnName("Emp_ID");

            entity.Property(e => e.EmpName)
                .HasMaxLength(250)
                .HasColumnName("Emp_name");

            entity.Property(e => e.EndDate)
                .HasMaxLength(10)
                .HasColumnName("End_Date");

            entity.Property(e => e.FacilityId).HasColumnName("Facility_ID");

            entity.Property(e => e.FinYear).HasColumnName("Fin_year");

            entity.Property(e => e.FreezingTime)
                .HasColumnType("time(5)")
                .HasColumnName("Freezing_Time");

            entity.Property(e => e.Id).HasColumnName("ID");

            entity.Property(e => e.InventoriesId).HasColumnName("Inventories_ID");

            entity.Property(e => e.InventoryName).HasMaxLength(50);

            entity.Property(e => e.ReceivingAccountCode)
                .HasMaxLength(50)
                .HasColumnName("Receiving_Account_Code");

            entity.Property(e => e.ReceivingAccountId).HasColumnName("Receiving_Account_ID");

            entity.Property(e => e.ReceivingAccountName)
                .HasMaxLength(255)
                .HasColumnName("Receiving_Account_Name");

            entity.Property(e => e.ReceivingAccountName2)
                .HasMaxLength(255)
                .HasColumnName("Receiving_Account_Name2");

            entity.Property(e => e.ReferenceNo).HasColumnName("Reference_No");

            entity.Property(e => e.StartDate)
                .HasMaxLength(10)
                .HasColumnName("Start_Date");

            entity.Property(e => e.StatusId).HasColumnName("Status_Id");

            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .HasColumnName("Status_Name");

            entity.Property(e => e.TransTypeId).HasColumnName("Trans_Type_ID");
        }
    }
}