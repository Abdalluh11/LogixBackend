using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.SchoolSchedule
{

    public partial class TTeacherDto
    {
        [Key]
        public int Id { get; set; }

        [StringLength(150)]
        public string? FullName { get; set; }

        public int? SubjectId { get; set; }
    }
    public partial class TTeacherfiltrDto
    {
        public int Id { get; set; }

        [StringLength(150)]
        public string? FullName { get; set; }

        public int? SubjectId { get; set; }
    }
    public partial class TTeacherEditDto
    {
        [Key]
        public int Id { get; set; }

        [StringLength(150)]
        public string? FullName { get; set; } = null!;

        public int? SubjectId { get; set; }
    }

}
