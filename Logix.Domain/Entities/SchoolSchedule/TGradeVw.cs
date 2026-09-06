using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Logix.Domain.SchoolSchedule
{
    [Keyless]
    public partial class TGradeVw
    {
        public int? Id { get; set; }

        [StringLength(50)]
        public string? Name { get; set; }

        [StringLength(4000)]
        public string? SectionName { get; set; }

        public int? NumberOfSections { get; set; }
    }
}
