using Logix.Domain.Hotel;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Infrastructure.EntityConfigurations.Hotel
{
    public  class HotTransactionTypeConfig :IEntityTypeConfiguration<HotTransactionType>
    {
       

        public void Configure(EntityTypeBuilder<HotTransactionType> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK__Hot_Tran__3214EC27D515DFA9");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
        }
    }
}
