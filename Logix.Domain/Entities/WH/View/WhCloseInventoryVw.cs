using System;
using System.Collections.Generic;

namespace Logix.Domain.WH
{
    public partial class WhCloseInventoryVw
    {
        public long Id { get; set; }
        public long? FacilityId { get; set; }
        public string? CloseDate { get; set; }
        public string? OpenDate { get; set; }
        public long? CreatedBy { get; set; }
        public bool? IsDeleted { get; set; }
        public string? UserFullname { get; set; }
        public long? CurFinYear { get; set; }
        public int CurFinYearName { get; set; }
        public long? NewFinYear { get; set; }
        public int NewFinYearName { get; set; }
    }
}
