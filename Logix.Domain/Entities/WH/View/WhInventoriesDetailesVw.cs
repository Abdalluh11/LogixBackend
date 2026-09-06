namespace Logix.Domain.WH
{
    public partial class WhInventoriesDetailesVw
    {
        public long Id { get; set; }
        public long? IdM { get; set; }
        public long? ItemId { get; set; }
        public long? UnitId { get; set; }
        public decimal? QtyReal { get; set; }
        public decimal? Deficit { get; set; }
        public decimal? Increase { get; set; }
        public string? Note { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        public string? ItemName { get; set; }
        public string? UnitName { get; set; }
        public string? ItemCode { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? AvgUnitCost { get; set; }
        public decimal? QtyCurrent { get; set; }
        public decimal? TotalCost { get; set; }
        public int? TransTypeId { get; set; }
        public long? ReferenceNo { get; set; }
        public bool? MisDeleted { get; set; }
    }
}
