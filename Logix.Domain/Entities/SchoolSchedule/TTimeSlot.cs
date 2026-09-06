using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.SchoolSchedule
{
    [Table("T_TimeSlots")]
    [Index("DayOfWeek", "PeriodNumber", Name = "UQ_TimeSlot", IsUnique = true)]
    public partial class TTimeSlot
    {
        [Key]
        public int Id { get; set; }

        public int DayOfWeek { get; set; }

        public int PeriodNumber { get; set; }
    }
}

