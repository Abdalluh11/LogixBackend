using System;
using System.Collections.Generic;

namespace Logix.Domain.WH
{
    public partial class WhItemsInventoryVw
    {
        public string? InventoryName { get; set; }
        public long Id { get; set; }
        public long? ItemId { get; set; }
        public long? InventoryId { get; set; }
        public decimal? ReOrderLevel { get; set; }
        public decimal? ReOrderQty { get; set; }
        public int? RequestType { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        public int? BranchId { get; set; }
        public string? BranchsId { get; set; }
        public long? CatId { get; set; }
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }
    }
}
