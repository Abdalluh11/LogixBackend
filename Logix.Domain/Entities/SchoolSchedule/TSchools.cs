using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.SchoolSchedule
{
    [Table("T_Schools")]
    public partial class TSchool
    {
        [Key]
        public int Id { get; set; }

        [StringLength(150)]
        public string Name { get; set; } = null!;

        [StringLength(250)]
        public string? Address { get; set; }

        [StringLength(20)]
        public string AcademicYear { get; set; } = null!;
    }
}
