using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.WH
{
    public class WhInventoriesMasterDto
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
        public string? Note { get; set; }
        public string? DateInventory { get; set; }
        public TimeSpan? FreezingTime { get; set; }
        public int? TransTypeId { get; set; }
        public long? ReferenceNo { get; set; }
        public long? DeliveryAccount { get; set; }
        public long? ReceivingAccount { get; set; }
    }
    public class WhInventoriesMasterEditDto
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
        public string? Note { get; set; }
        public string? DateInventory { get; set; }
        public TimeSpan? FreezingTime { get; set; }
        public int? TransTypeId { get; set; }
        public long? ReferenceNo { get; set; }
        public long? DeliveryAccount { get; set; }
        public long? ReceivingAccount { get; set; }
    }
}
