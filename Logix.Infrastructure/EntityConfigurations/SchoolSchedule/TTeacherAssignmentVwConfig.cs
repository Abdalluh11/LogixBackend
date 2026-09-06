using Logix.Domain.SchoolSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.SchoolSchedule
{
    public class TTeacherAssignmentVwConfig : IEntityTypeConfiguration<TTeacherAssignmentVw>
    {
        public void Configure(EntityTypeBuilder<TTeacherAssignmentVw> entity)
        {
            entity.ToView("T_TeacherAssignment_VW");
        }
    }
}
