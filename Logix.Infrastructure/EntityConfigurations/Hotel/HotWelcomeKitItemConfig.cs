using Logix.Domain.Hotel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Infrastructure.EntityConfigurations.Hotel
{
    public class HotWelcomeKitItemConfig : IEntityTypeConfiguration<HotWelcomeKitItem>
    {
        public void Configure(EntityTypeBuilder<HotWelcomeKitItem> builder)
        {
            // تحديد المفتاح الأساسي واسمه في قاعدة البيانات
            builder.HasKey(e => e.Id).HasName("PK__Hot_Welc__3214EC2717CFD989");

            // تعيين القيمة الافتراضية للعمود في قاعدة البيانات
            builder.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

            // تعيين قيمة افتراضية ثابتة
            builder.Property(e => e.IsDeleted).HasDefaultValue(false);
            builder.Property(e => e.Quantity).HasDefaultValue(1);
        }
    }
}
