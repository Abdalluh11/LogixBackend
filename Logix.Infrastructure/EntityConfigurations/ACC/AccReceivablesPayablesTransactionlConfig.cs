using Logix.Domain.ACC;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.ACC
{
    public class AccReceivablesPayablesTransactionlConfig : IEntityTypeConfiguration<AccReceivablesPayablesTransaction>
    {
        public void Configure(EntityTypeBuilder<AccReceivablesPayablesTransaction> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

        }


    }

}
