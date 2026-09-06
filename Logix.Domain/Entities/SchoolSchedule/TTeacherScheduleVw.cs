using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.SchoolSchedule
{
    [Keyless]
    public partial class TTeacherScheduleVw
    {
        public int? Id { get; set; }

        public int TeacherId { get; set; }

        [StringLength(8)]
        public string? DayName { get; set; }
        public int? DayOfWeekNum { get; set; }
        [Column("Period_1")]
        [StringLength(166)]
        public string? Period1 { get; set; }
        [Column("Period_2")]
        [StringLength(166)]
        public string? Period2 { get; set; }
        [Column("Period_3")]
        [StringLength(166)]
        public string? Period3 { get; set; }
        [Column("Period_4")]
        [StringLength(166)]
        public string? Period4 { get; set; }
        [Column("Period_5")]
        [StringLength(166)]
        public string? Period5 { get; set; }
        [Column("Period_6")]
        [StringLength(166)]
        public string? Period6 { get; set; }
        [Column("Period_7")]
        [StringLength(166)]
        public string? Period7 { get; set; }
    }
}
