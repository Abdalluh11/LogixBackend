using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Logix.Domain.SchoolSchedule
{
    [Keyless]
    public partial class TTecherVw
    {
        public int? Id { get; set; }

        [StringLength(150)]
        public string? TeacherName { get; set; }

        [StringLength(100)]
        public string? SubjectName { get; set; }

        [StringLength(253)]
        public string? FullInfo { get; set; }
    }

}
