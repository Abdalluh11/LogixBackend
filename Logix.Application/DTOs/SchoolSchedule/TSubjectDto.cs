using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.SchoolSchedule
{
    public partial class TSubjectDto
    {
        [Key]
        public int Id { get; set; }

        [StringLength(100)]
        public string? Name { get; set; }
    }
    public partial class TSubjectfilterDto
    {


        [StringLength(100)]
        public string? Name { get; set; }
    }
    public partial class TSubjectEditDto
    {
        [Key]
        public int Id { get; set; }
        [StringLength(100)]
        public string? Name { get; set; }
    }
}
