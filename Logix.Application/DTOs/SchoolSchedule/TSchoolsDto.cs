using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.SchoolSchedule
{
    public partial class TSchoolsfilterDto
    {
        [Key]
        public int? Id { get; set; }

        [StringLength(150)]
        public string? Name { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        [StringLength(20)]
        public string? AcademicYear { get; set; }
    }
    public partial class TSchoolsDto
    {
        [Key]
        public int? Id { get; set; }

        [StringLength(150)]
        public string? Name { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        [StringLength(20)]
        public string? AcademicYear { get; set; }
    }
    public partial class TSchoolsEditDto
    {
        [Key]
        public int Id { get; set; }

        [StringLength(150)]
        public string? Name { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        [StringLength(20)]
        public string? AcademicYear { get; set; }
    }

}
