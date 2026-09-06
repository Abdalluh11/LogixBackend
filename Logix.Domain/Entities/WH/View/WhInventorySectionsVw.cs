using System;
using System.Collections.Generic;

namespace Logix.Domain.WH
{
    public partial class WhInventorySectionsVw
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? InventoryId { get; set; }
        public bool? IsDeleted { get; set; }
        public string? InventoryName { get; set; }
        public decimal? Rate { get; set; }
        public string? Name2 { get; set; }
    }
}
