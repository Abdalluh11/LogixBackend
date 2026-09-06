using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.SchoolSchedule
{
    [Table("T_Teachers")]
    public partial class TTeacher
    {
        [Key]
        public int Id { get; set; }
        [StringLength(150)]
        public string FullName { get; set; } = null!;
        public int SubjectId { get; set; }
    }
}
