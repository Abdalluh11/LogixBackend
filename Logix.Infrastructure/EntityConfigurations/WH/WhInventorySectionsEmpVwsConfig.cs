
using Logix.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    public class WhInventorySectionsEmpVwsConfig : IEntityTypeConfiguration<WhInventorySectionsEmpVw>
    {
        public void Configure(EntityTypeBuilder<WhInventorySectionsEmpVw> entity)
        {
            entity.HasNoKey();

            entity.ToView("WH_Inventory_Sections_Emp_VW");

            entity.Property(e => e.EmpCode)
                .HasMaxLength(50)
                .HasColumnName("Emp_Code");

            entity.Property(e => e.EmpId).HasColumnName("EMP_ID");

            entity.Property(e => e.EmpName)
                .HasMaxLength(250)
                .HasColumnName("Emp_name");

            entity.Property(e => e.Id).HasColumnName("ID");

            entity.Property(e => e.SectionsId).HasColumnName("Sections_ID");
        }
    }
}
