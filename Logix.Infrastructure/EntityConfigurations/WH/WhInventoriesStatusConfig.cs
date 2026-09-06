
using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
     public class WhInventoriesStatusConfig : IEntityTypeConfiguration<WhInventoriesStatus>
    {
       
        public void Configure(EntityTypeBuilder<WhInventoriesStatus> entity)
        {
            entity.ToTable("WH_Inventories_Status");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");

            entity.Property(e => e.StatusName)
                .HasMaxLength(50)
                .HasColumnName("Status_Name");

            entity.Property(e => e.StatusName2)
                .HasMaxLength(50)
                .HasColumnName("Status_Name2");
        }
    }
}
