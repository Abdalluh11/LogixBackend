
using Logix.Domain.WH;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WH
{
    public class WhInventoriesTransactionsTypeConfig : IEntityTypeConfiguration<WhInventoriesTransactionsType>
    {
       
        public void Configure(EntityTypeBuilder<WhInventoriesTransactionsType> entity)
        {
            entity.ToTable("WH_Inventories_Transactions_Type");

            entity.Property(e => e.Id).HasColumnName("ID");

            entity.Property(e => e.Name).HasMaxLength(50);

            entity.Property(e => e.Name2).HasMaxLength(50);
        }
    }
}
