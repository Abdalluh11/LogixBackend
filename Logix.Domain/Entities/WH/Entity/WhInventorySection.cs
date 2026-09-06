namespace Logix.Domain.WH
{
    public partial class WhInventorySection
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? InventoryId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        public decimal? Rate { get; set; }
        public string? Name2 { get; set; }
    }
}
