using Logix.Domain.ACC;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.ACC
{
    public class AccJournalMasterStatuslConfig : IEntityTypeConfiguration<AccJournalMasterStatus>
    {
        public void Configure(EntityTypeBuilder<AccJournalMasterStatus> entity)
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

        }
    }



}
