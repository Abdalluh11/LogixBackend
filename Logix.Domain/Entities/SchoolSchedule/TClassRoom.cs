using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.SchoolSchedule
{
    [Table("T_ClassRooms")]
    public partial class TClassRoom
    {
        [Key]
        public int Id { get; set; }

        [StringLength(10)]
        public string? SectionName { get; set; }

        public int GradeId { get; set; }
    }

}
