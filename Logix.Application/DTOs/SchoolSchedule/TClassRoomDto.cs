using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.SchoolSchedule
{
    public partial class TClassRoomDto
    {
        [Key]
        public int Id { get; set; }

        [StringLength(10)]
        public string? SectionName { get; set; } = null!;

        public int? GradeId { get; set; }
    }
    public partial class TClassRoomEditDto
    {

        public int Id { get; set; }

        [StringLength(10)]
        public string? SectionName { get; set; } = null!;

        public int? GradeId { get; set; }

    }
}
