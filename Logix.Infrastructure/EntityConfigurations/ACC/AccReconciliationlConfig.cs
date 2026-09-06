using Logix.Domain.ACC;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.ACC
{
    public class AccReconciliationlConfig : IEntityTypeConfiguration<AccReconciliation>
    {
        public void Configure(EntityTypeBuilder<AccReconciliation> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

        }


    }

}
