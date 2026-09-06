using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Logix.Domain.SchoolSchedule
{
    [Keyless]
    public partial class TClassRoomVw
    {
        public int? ClassRoomId { get; set; }

        [StringLength(63)]
        public string? FullName { get; set; }

        [StringLength(50)]
        public string? GradeName { get; set; }

        [StringLength(10)]
        public string? SectionName { get; set; }
        public int? NumberOfSections { get; set; }
    }
}
