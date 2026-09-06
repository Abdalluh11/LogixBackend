using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.SchoolSchedule
{
    public partial class TTeacherAssignmentDto
    {
        [Key]
        public int Id { get; set; }

        public int? TeacherId { get; set; }

        public int? ClassRoomId { get; set; }

        public int? WeeklyPeriodsRequired { get; set; }
    }
    public partial class TTeacherAssignmentEditDto
    {
        [Key]
        public int Id { get; set; }

        public int? TeacherId { get; set; }

        public int? ClassRoomId { get; set; }

        public int? WeeklyPeriodsRequired { get; set; }
    }
    public partial class TTeacherAssignmentfilterDto
    {
        [Key]
        public int Id { get; set; }

        public int? TeacherId { get; set; }

        public int? ClassRoomId { get; set; }

        public int? WeeklyPeriodsRequired { get; set; }
    }
}
