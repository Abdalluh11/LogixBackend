namespace Logix.Domain.WH
{
    public partial class WhInventorySectionsEmp
    {
        public long Id { get; set; }
        public long? SectionsId { get; set; }
        public long? EmpId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
