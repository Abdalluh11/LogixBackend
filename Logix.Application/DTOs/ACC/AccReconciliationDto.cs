namespace Logix.Application.DTOs.ACC
{
    public partial class AccReconciliationDto
    {
        
        public long Id { get; set; }
        public long? Code { get; set; }
     
        public string? RDate { get; set; }
       
        public string? LastRDate { get; set; }
        
        public long? BankId { get; set; }
        
        public long? AccountId { get; set; }
       
        public string? StatementDate { get; set; }
       
        public decimal? BeginningBalance { get; set; }
        
        public decimal? EndingBalance { get; set; }
        
        public decimal? TotalCredit { get; set; }
        
        public decimal? TotalDebit { get; set; }
        public long CreatedBy { get; set; }
       
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
       
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
       
        public decimal? BankBalance { get; set; }
       
        public decimal? Remaining { get; set; }
       
        public decimal? AccountBalance { get; set; }
    }

    public partial class AccReconciliationEditDto
    {

        public long Id { get; set; }
        public long? Code { get; set; }

        public string? RDate { get; set; }

        public string? LastRDate { get; set; }

        public long? BankId { get; set; }

        public long? AccountId { get; set; }

        public string? StatementDate { get; set; }

        public decimal? BeginningBalance { get; set; }

        public decimal? EndingBalance { get; set; }

        public decimal? TotalCredit { get; set; }

        public decimal? TotalDebit { get; set; }
        public long CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }
       

        public decimal? BankBalance { get; set; }

        public decimal? Remaining { get; set; }

        public decimal? AccountBalance { get; set; }
    }
}
