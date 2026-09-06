
using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    public class WhInventoriesVwConfig : IEntityTypeConfiguration<WhInventoriesVw>
    {
        public void Configure(EntityTypeBuilder<WhInventoriesVw> entity)
        {
            entity.HasNoKey();

            entity.ToView("WH_Inventories_VW");

            entity.Property(e => e.AccAccountCode)
                .HasMaxLength(50)
                .HasColumnName("Acc_Account_Code");

            entity.Property(e => e.AccAccountName)
                .HasMaxLength(255)
                .HasColumnName("Acc_Account_Name");

            entity.Property(e => e.AccountId)
                .HasColumnName("Account_ID");

            entity.Property(e => e.BraName)
                .HasColumnName("BRA_NAME");

            entity.Property(e => e.BranchId)
                .HasColumnName("Branch_ID");

            entity.Property(e => e.BranchsId)
                .HasColumnName("Branchs_ID");

            entity.Property(e => e.Code)
                .HasMaxLength(50);

            entity.Property(e => e.EmpId)
                .HasMaxLength(50)
                .HasColumnName("Emp_ID");

            entity.Property(e => e.EmpName)
                .HasMaxLength(250)
                .HasColumnName("Emp_name");

            entity.Property(e => e.FacilityId)
                .HasColumnName("Facility_ID");

            entity.Property(e => e.Id)
                .HasColumnName("ID");

            entity.Property(e => e.InventoryName)
                .HasMaxLength(50);

            entity.Property(e => e.InventoryName2)
                .HasMaxLength(50);

            entity.Property(e => e.Location)
                .HasMaxLength(255);

            entity.Property(e => e.Phone)
                .HasMaxLength(50);

            entity.Property(e => e.StatusId)
                .HasColumnName("Status_Id");

            entity.Property(e => e.StorekeeperId)
                .HasColumnName("Storekeeper_ID");

            entity.Property(e => e.StorekeeperName)
                .HasMaxLength(50)
                .HasColumnName("Storekeeper_Name");

            entity.Property(e => e.UsersPermission)
                .HasColumnName("Users_Permission");
        }
    }
}