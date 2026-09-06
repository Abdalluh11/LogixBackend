
using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    public class WhInventoryConfig : IEntityTypeConfiguration<WhInventory>
    {
        public void Configure(EntityTypeBuilder<WhInventory> entity)
        {
            entity.ToTable("WH_Inventories");

            entity.Property(e => e.Id).HasColumnName("ID");

            entity.Property(e => e.AccountId).HasColumnName("Account_ID");

            entity.Property(e => e.BranchId).HasColumnName("Branch_ID");

            entity.Property(e => e.BranchsId).HasColumnName("Branchs_ID");

            entity.Property(e => e.Code).HasMaxLength(50);

            entity.Property(e => e.CreatedOn)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.FacilityId).HasColumnName("Facility_ID");

            entity.Property(e => e.InventoryName).HasMaxLength(50);

            entity.Property(e => e.InventoryName2).HasMaxLength(50);

            entity.Property(e => e.Location).HasMaxLength(255);

            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

            entity.Property(e => e.Phone).HasMaxLength(50);

            entity.Property(e => e.StatusId)
                .HasColumnName("Status_Id")
                .HasDefaultValueSql("((1))");

            entity.Property(e => e.StorekeeperId).HasColumnName("Storekeeper_ID");

            entity.Property(e => e.StorekeeperName)
                .HasMaxLength(50)
                .HasColumnName("Storekeeper_Name");

            entity.Property(e => e.UsersPermission).HasColumnName("Users_Permission");


        }
    }
}
