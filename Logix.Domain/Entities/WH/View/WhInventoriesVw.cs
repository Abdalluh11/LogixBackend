namespace Logix.Domain.WH
{
    public partial class WhInventoriesVw
    {
        public long Id { get; set; }
        public string? InventoryName { get; set; }
        public string? InventoryName2 { get; set; }
        public string? Code { get; set; }
        public string? Phone { get; set; }
        public long? StorekeeperId { get; set; }
        public string? StorekeeperName { get; set; }
        public int? BranchId { get; set; }
        public long? FacilityId { get; set; }
        public int? StatusId { get; set; }
        public string? Location { get; set; }
        public string? Note { get; set; }
        public bool IsDeleted { get; set; }
        public string? EmpName { get; set; }
        public string? EmpId { get; set; }
        public string? BraName { get; set; }
        public long? AccountId { get; set; }
        public string? AccAccountName { get; set; }
        public string? AccAccountCode { get; set; }
        public string? BranchsId { get; set; }
        public string? UsersPermission { get; set; }
    }
}
