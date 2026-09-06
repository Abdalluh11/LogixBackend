using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.Hotel
{
    [Table("Hot_Tax")]
    public partial class HotTax
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }

        [StringLength(100)]
        public string TaxName { get; set; } = null!;
        [StringLength(100)]
        public string? TaxName2 { get; set; }
        [Column(TypeName = "decimal(12, 5)")]
        public decimal? TaxValue { get; set; }
        public string? Description { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? IsEnable { get; set; }
        public long? ValueType { get; set; }
    }

}
