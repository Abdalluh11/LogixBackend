namespace Logix.Domain.WH
{
    public partial class WhInventoriesDetail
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
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? TotalCost { get; set; }
    }
}
