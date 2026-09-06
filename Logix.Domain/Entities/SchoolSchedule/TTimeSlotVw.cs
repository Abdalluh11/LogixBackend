using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Logix.Domain.SchoolSchedule
{
    [Keyless]
    public partial class TTimeSlotVw
    {
        public int? Id { get; set; }

        public int? DayOfWeek { get; set; }

        public int? PeriodNumber { get; set; }

        [StringLength(27)]
        public string? FullSlotName { get; set; }
    }
}
