namespace Logix.Domain.WH
{
    public partial class WhInventory
    {
        public long Id { get; set; }
        public string? InventoryName { get; set; }
        public string? Code { get; set; }
        public string? Phone { get; set; }
        public long? StorekeeperId { get; set; }
        public string? StorekeeperName { get; set; }
        public int? BranchId { get; set; }
        public long? FacilityId { get; set; }
        public int? StatusId { get; set; }
        public string? Location { get; set; }
        public string? Note { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
        public long? AccountId { get; set; }
        public string? BranchsId { get; set; }
        public string? UsersPermission { get; set; }
        public string? InventoryName2 { get; set; }
    }
}
