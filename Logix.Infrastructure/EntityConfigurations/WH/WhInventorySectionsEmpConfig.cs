
using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    public class WhInventorySectionsEmpConfig : IEntityTypeConfiguration<WhInventorySectionsEmp>
    {
       
        public void Configure(EntityTypeBuilder<WhInventorySectionsEmp> entity)
        {
            entity.ToTable("WH_Inventory_Sections_Emp");

            entity.Property(e => e.Id).HasColumnName("ID");

            entity.Property(e => e.CreatedOn).HasColumnType("datetime");

            entity.Property(e => e.EmpId).HasColumnName("EMP_ID");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

            entity.Property(e => e.SectionsId).HasColumnName("Sections_ID");
            //          

        }
    }
}
