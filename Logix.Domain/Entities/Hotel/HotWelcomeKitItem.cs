using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.Hotel
{
    [Table("Hot_WelcomeKit_Item")]
    public partial class HotWelcomeKitItem
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }

        [Column("Hot_WelcomeKitID")]
        public long HotWelcomeKitId { get; set; }

        [StringLength(100)]
        public string ItemName { get; set; } = null!;

        public int? Quantity { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
