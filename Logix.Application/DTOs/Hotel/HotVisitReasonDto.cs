using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.Hotel
{
    public partial class HotVisitReasonDto
    {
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
    public partial class HotVisitReasonEditDto
    {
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
