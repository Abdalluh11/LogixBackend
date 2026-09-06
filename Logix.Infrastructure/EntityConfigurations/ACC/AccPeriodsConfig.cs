using Logix.Domain.ACC;
using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.ACC
{
    public class AccPeriodsConfig : IEntityTypeConfiguration<AccPeriod>
    {
        public void Configure(EntityTypeBuilder<AccPeriod> entity)
        {
            entity.Property(e => e.FlagDelete).HasDefaultValueSql("((0))");

            entity.Property(e => e.PeriodEndDateGregorian).IsFixedLength();

            entity.Property(e => e.PeriodEndDateHijri).IsFixedLength();

            entity.Property(e => e.PeriodStartDateGregorian).IsFixedLength();

            entity.Property(e => e.PeriodStartDateHijri).IsFixedLength();
        }

      
    }
}
