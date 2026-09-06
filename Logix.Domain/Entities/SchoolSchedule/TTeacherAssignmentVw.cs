using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Logix.Domain.SchoolSchedule
{
    [Keyless]
    public partial class TTeacherAssignmentVw
    {
        public int? AssignmentId { get; set; }

        [StringLength(150)]
        public string? TeacherName { get; set; }

        [StringLength(63)]
        public string? ClassRoomFullName { get; set; }

        public int? WeeklyPeriodsRequired { get; set; }

        [StringLength(216)]
        public string? TeacherWithClass { get; set; }
    }
}
