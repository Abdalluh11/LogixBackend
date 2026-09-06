using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TTecherVwConfig : IEntityTypeConfiguration<TTecherVw>
    {
        public void Configure(EntityTypeBuilder<TTecherVw> entity)
        {
            entity.ToView("T_Techer_VW");
        }
    }

}