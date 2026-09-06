using System;
using System.Collections.Generic;

namespace Logix.Domain.WH
{
    public partial class WhInventoriesMasterVw
    {
        public long Id { get; set; }
        public long? Code { get; set; }
        public long? EmpId { get; set; }
        public long? InventoriesId { get; set; }
        public long? BranchId { get; set; }
        public long? FinYear { get; set; }
        public long? FacilityId { get; set; }
        public string? Date { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public int? StatusId { get; set; }
        public bool? IsDeleted { get; set; }
        public string? EmpName { get; set; }
        public string? InventoryName { get; set; }
        public string? Note { get; set; }
        public string? EmpCode { get; set; }
        public string? DateInventory { get; set; }
        public TimeSpan? FreezingTime { get; set; }
        public int? TransTypeId { get; set; }
        public long? ReferenceNo { get; set; }
        public string? StatusName { get; set; }
        public string? BraName { get; set; }
        public long? DeliveryAccountId { get; set; }
        public string? DeliveryAccountName { get; set; }
        public string? DeliveryAccountName2 { get; set; }
        public string? DeliveryAccountCode { get; set; }
        public long? ReceivingAccountId { get; set; }
        public string? ReceivingAccountName { get; set; }
        public string? ReceivingAccountName2 { get; set; }
        public string? ReceivingAccountCode { get; set; }
    }
}
