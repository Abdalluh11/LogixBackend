using Logix.Domain.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.WH
{
    [Table("WH_Units")]
    public partial class WhUnit : TraceEntity
    {
        [Key]
        public long UnitId { get; set; }
        [StringLength(150)]
        public string? UnitName { get; set; }
        [StringLength(150)]
        public string? UnitName2 { get; set; }
    }
}
