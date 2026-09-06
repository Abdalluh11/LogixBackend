using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysExchangeRateListVWConfig : IEntityTypeConfiguration<SysExchangeRateListVW>
    {
        public void Configure(EntityTypeBuilder<SysExchangeRateListVW> entity)
        {
            entity.ToView("Sys_Exchange_Rate_List_VW");
        }
    }
}
