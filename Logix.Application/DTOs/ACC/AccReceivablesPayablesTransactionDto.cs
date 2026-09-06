namespace Logix.Application.DTOs.ACC
{
    public class AccReceivablesPayablesTransactionDto
    {

        public long Id { get; set; }
        public long? No { get; set; }

        public string? Code { get; set; }

        public int? RpTypeId { get; set; }

        public int? StatusId { get; set; }

        public string? TDate { get; set; }

        public decimal? Amount { get; set; }
        public long CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }

        public long? FacilityId { get; set; }

        public long? BranchId { get; set; }

        public int? CurrencyId { get; set; }

        public decimal? ExchangeRate { get; set; }
        public string? Note { get; set; }

        public int? FinYear { get; set; }

        public long? CollectionEmpId { get; set; }

        public long? ReferenceNo { get; set; }
    }

    public class AccReceivablesPayablesTransactionEditDto
    {

        public long Id { get; set; }
        public long? No { get; set; }

        public string? Code { get; set; }

        public int? RpTypeId { get; set; }

        public int? StatusId { get; set; }

        public string? TDate { get; set; }

        public decimal? Amount { get; set; }
        public long CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }

        public long? FacilityId { get; set; }

        public long? BranchId { get; set; }

        public int? CurrencyId { get; set; }

        public decimal? ExchangeRate { get; set; }
        public string? Note { get; set; }

        public int? FinYear { get; set; }

        public long? CollectionEmpId { get; set; }

        public long? ReferenceNo { get; set; }
    }

}
  


