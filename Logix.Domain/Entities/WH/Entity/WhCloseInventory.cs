namespace Logix.Domain.WH
{
    public partial class WhCloseInventory
    {
        public long Id { get; set; }
        public long? CurFinYear { get; set; }
        public long? NewFinYear { get; set; }
        public long? FacilityId { get; set; }
        public string? CloseDate { get; set; }
        public string? OpenDate { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
