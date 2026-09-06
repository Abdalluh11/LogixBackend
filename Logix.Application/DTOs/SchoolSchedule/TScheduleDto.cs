using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.SchoolSchedule
{
    public partial class TScheduleDto
    {
        [Key]
        public int Id { get; set; }

        public int? TeacherAssignmentId { get; set; }

        public int? TimeSlotId { get; set; }
    }
    public partial class TScheduleEditDto
    {
        [Key]
        public int Id { get; set; }

        public int? TeacherAssignmentId { get; set; }

        public int? TimeSlotId { get; set; }
    }
}