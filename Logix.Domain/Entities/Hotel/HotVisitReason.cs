using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Domain.Hotel
{
    [Table("Hot_VisitReasons")]
    public partial class HotVisitReason
    {
        [Key]
        public long Id { get; set; }

        public int VisitCode { get; set; }

        public string ReasonNameAr { get; set; } = null!;

        public string ReasonNameEn { get; set; } = null!;

        public bool IsActive { get; set; }

        public long CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool IsDeleted { get; set; }
    }

}
