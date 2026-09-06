using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.SchoolSchedule
{

    [Table("T_Schedules")]
    public partial class TSchedule
    {
        [Key]
        public int Id { get; set; }

        public int TeacherAssignmentId { get; set; }

        public int TimeSlotId { get; set; }
    }
}
