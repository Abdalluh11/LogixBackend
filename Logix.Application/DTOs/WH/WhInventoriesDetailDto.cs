using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.WH
{
    public class WhInventoriesDetailDto
    {
        public long Id { get; set; }
        public long? IdM { get; set; }
        public long? ItemId { get; set; }
        public long? UnitId { get; set; }
        public decimal? QtyCurrent { get; set; }
        public decimal? QtyReal { get; set; }
        public decimal? Deficit { get; set; }
        public decimal? Increase { get; set; }
        public string? Note { get; set; }
        public bool? IsDeleted { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? TotalCost { get; set; }
    }
    public class WhInventoriesDetailEditDto
    {
        public long Id { get; set; }
        public long? IdM { get; set; }
        public long? ItemId { get; set; }
        public long? UnitId { get; set; }
        public decimal? QtyCurrent { get; set; }
        public decimal? QtyReal { get; set; }
        public decimal? Deficit { get; set; }
        public decimal? Increase { get; set; }
        public string? Note { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? TotalCost { get; set; }
    }
}
