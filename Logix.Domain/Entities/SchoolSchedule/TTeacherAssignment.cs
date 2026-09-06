using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.SchoolSchedule
{
    [Table("T_TeacherAssignments")]
    [Index("TeacherId", "ClassRoomId", Name = "UQ_Assignment", IsUnique = true)]
    public partial class TTeacherAssignment
    {
        [Key]
        public int Id { get; set; }
        public int TeacherId { get; set; }
        public int ClassRoomId { get; set; }
        public int WeeklyPeriodsRequired { get; set; }
    }
}
